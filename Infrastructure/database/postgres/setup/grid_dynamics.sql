\set ON_ERROR_STOP on
\if :{?google_client_id}
\else
\echo Supply the configured Google OAuth client ID as google_client_id.
\quit 3
\endif
BEGIN;
INSERT INTO tenants(name, slug, email_domain, status)
SELECT 'Grid Dynamics', 'grid-dynamics', 'griddynamics.com', 'ACTIVE'
WHERE NOT EXISTS (SELECT 1 FROM tenants WHERE lower(email_domain)='griddynamics.com');
DO $$ BEGIN
 IF NOT EXISTS (SELECT 1 FROM tenants WHERE lower(email_domain)='griddynamics.com' AND status='ACTIVE') THEN
  RAISE EXCEPTION 'The Grid Dynamics tenant is not active';
 END IF;
 IF EXISTS (SELECT 1 FROM users u JOIN tenants t ON t.id=u.tenant_id
            WHERE lower(u.email)='rc.gamer.2510@gmail.com'
              AND lower(t.email_domain) IS DISTINCT FROM 'griddynamics.com') THEN
  RAISE EXCEPTION 'Administrator email already belongs to another organization';
 END IF;
END $$;
INSERT INTO tenant_settings(tenant_id)
SELECT id FROM tenants WHERE lower(email_domain)='griddynamics.com'
ON CONFLICT (tenant_id) DO NOTHING;
INSERT INTO roles(tenant_id,code,name,description)
SELECT t.id, r.code,r.name,r.description FROM tenants t CROSS JOIN (VALUES
 ('OWNER','Owner','Organization owner with full access to manage tenants and billing/plans'),
 ('ADMIN','Administrator','Organization administration'),
 ('DEVELOPER','Developer','Assigned project and issue access')
) r(code,name,description) WHERE lower(t.email_domain)='griddynamics.com'
ON CONFLICT (tenant_id,code) DO NOTHING;
INSERT INTO role_permissions(role_id,permission_id)
SELECT r.id,p.id FROM roles r JOIN tenants t ON t.id=r.tenant_id CROSS JOIN permissions p
WHERE lower(t.email_domain)='griddynamics.com' AND (r.code='OWNER' OR r.code='ADMIN' OR
 (r.code='DEVELOPER' AND p.code IN ('USER_VIEW','TEAM_VIEW','PROJECT_VIEW','ISSUE_VIEW',
 'ISSUE_CREATE','ISSUE_UPDATE','ISSUE_ASSIGN','ISSUE_TRANSITION','ISSUE_COMMENT_CREATE',
 'WORKLOG_VIEW','WORKLOG_CREATE','WORKLOG_UPDATE','WORKLOG_DELETE','TIMESHEET_VIEW','EMPLOYEE_VIEW','EMPLOYEE_UPDATE_SELF')))
ON CONFLICT DO NOTHING;
INSERT INTO identity_providers(tenant_id,provider_name,provider_type,client_id,authority,enabled)
SELECT t.id,'Google','GOOGLE',:'google_client_id','https://accounts.google.com',true
FROM tenants t WHERE lower(t.email_domain)='griddynamics.com'
AND NOT EXISTS (SELECT 1 FROM identity_providers p WHERE p.tenant_id=t.id AND p.provider_type='GOOGLE');
INSERT INTO users(tenant_id,email,display_name,status,email_verified)
SELECT id,'rc.gamer.2510@gmail.com','rc.gamer.2510@gmail.com','ACTIVE',true
FROM tenants t WHERE lower(email_domain)='griddynamics.com'
AND NOT EXISTS (SELECT 1 FROM users u WHERE u.tenant_id=t.id AND lower(u.email)='rc.gamer.2510@gmail.com');
INSERT INTO user_roles(tenant_id,user_id,role_id)
SELECT t.id,u.id,r.id FROM tenants t JOIN users u ON u.tenant_id=t.id JOIN roles r ON r.tenant_id=t.id
WHERE lower(t.email_domain)='griddynamics.com' AND lower(u.email)='rc.gamer.2510@gmail.com' AND (r.code='OWNER' OR r.code='ADMIN')
ON CONFLICT DO NOTHING;

CREATE TABLE IF NOT EXISTS local_credentials (
 user_id BIGINT PRIMARY KEY REFERENCES users(id) ON DELETE CASCADE,
 password_hash VARCHAR(512) NOT NULL,
 failed_attempts INTEGER NOT NULL DEFAULT 0,
 locked_until TIMESTAMPTZ,
 created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
 updated_at TIMESTAMPTZ NOT NULL DEFAULT now(),
 is_temporary BOOLEAN NOT NULL DEFAULT FALSE,
 must_change_password BOOLEAN NOT NULL DEFAULT FALSE,
 password_expires_at TIMESTAMPTZ,
 temp_password_issued_at TIMESTAMPTZ
);

ALTER TABLE local_credentials ADD COLUMN IF NOT EXISTS is_temporary BOOLEAN NOT NULL DEFAULT FALSE;
ALTER TABLE local_credentials ADD COLUMN IF NOT EXISTS must_change_password BOOLEAN NOT NULL DEFAULT FALSE;
ALTER TABLE local_credentials ADD COLUMN IF NOT EXISTS password_expires_at TIMESTAMPTZ;
ALTER TABLE local_credentials ADD COLUMN IF NOT EXISTS temp_password_issued_at TIMESTAMPTZ;

CREATE TABLE IF NOT EXISTS email_verifications (
 token_hash VARCHAR(64) PRIMARY KEY,
 tenant_id BIGINT NOT NULL REFERENCES tenants(id) ON DELETE CASCADE,
 email VARCHAR(320) NOT NULL,
 display_name VARCHAR(200) NOT NULL,
 created_at TIMESTAMPTZ NOT NULL DEFAULT now(),
 expires_at TIMESTAMPTZ NOT NULL,
 consumed_at TIMESTAMPTZ
);
CREATE INDEX IF NOT EXISTS ix_email_verifications_email_created_at ON email_verifications(email,created_at);

INSERT INTO local_credentials(user_id, password_hash, failed_attempts, created_at, updated_at, is_temporary, must_change_password)
SELECT u.id, 'AQAAAAIAAzRQAAAAEKhGC0KqInyO3Qur7Uavj0pcnIkD9tstiUysz1GTa3kX4X/d/FJ042aubefMs+xPxw==', 0, now(), now(), false, false
FROM users u JOIN tenants t ON t.id=u.tenant_id
WHERE lower(u.email)='rc.gamer.2510@gmail.com'
ON CONFLICT (user_id) DO UPDATE SET 
 password_hash = EXCLUDED.password_hash,
 is_temporary = EXCLUDED.is_temporary,
 must_change_password = EXCLUDED.must_change_password;

COMMIT;
