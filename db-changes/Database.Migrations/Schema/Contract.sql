WITH app_tables AS (
    SELECT c.oid, c.relname FROM pg_class c
    JOIN pg_namespace n ON n.oid=c.relnamespace
    WHERE n.nspname='public' AND c.relkind='r'
      AND c.relname NOT IN ('__EFMigrationsHistory','__SchemaMigrationsHistory')
), entries AS (
    SELECT 'table|' || relname AS value FROM app_tables
    UNION ALL
    SELECT 'column|' || t.relname || '|' || a.attname || '|' ||
        format_type(a.atttypid,a.atttypmod) || '|notnull=' || a.attnotnull ||
        '|identity=' || a.attidentity::text || '|generated=' || a.attgenerated::text ||
        '|default=' || coalesce(pg_get_expr(d.adbin,d.adrelid),'')
    FROM app_tables t JOIN pg_attribute a ON a.attrelid=t.oid
    LEFT JOIN pg_attrdef d ON d.adrelid=a.attrelid AND d.adnum=a.attnum
    WHERE a.attnum>0 AND NOT a.attisdropped
    UNION ALL
    SELECT 'constraint|' || t.relname || '|' || pg_get_constraintdef(c.oid)
    FROM app_tables t JOIN pg_constraint c ON c.conrelid=t.oid WHERE c.contype IN ('c','f','x')
    UNION ALL
    SELECT 'index|' || t.relname || '|' ||
        regexp_replace(pg_get_indexdef(i.indexrelid), '^CREATE (UNIQUE )?INDEX [^ ]+ ON ', 'CREATE \1INDEX ON ')
    FROM app_tables t JOIN pg_index i ON i.indrelid=t.oid
    UNION ALL
    SELECT 'trigger|' || t.relname || '|' || pg_get_triggerdef(g.oid)
    FROM app_tables t JOIN pg_trigger g ON g.tgrelid=t.oid WHERE NOT g.tgisinternal
    UNION ALL
    SELECT 'function|' || p.proname || '|' || pg_get_functiondef(p.oid)
    FROM pg_proc p JOIN pg_namespace n ON n.oid=p.pronamespace
    WHERE n.nspname='public' AND NOT EXISTS (
        SELECT 1 FROM pg_depend d WHERE d.classid='pg_proc'::regclass AND d.objid=p.oid AND d.deptype='e')
    UNION ALL
    SELECT 'extension|' || extname FROM pg_extension WHERE extname <> 'plpgsql'
)
SELECT DISTINCT value FROM entries ORDER BY value;
