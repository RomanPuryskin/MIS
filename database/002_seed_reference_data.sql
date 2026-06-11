BEGIN;

INSERT INTO mis.roles (code, name, description, is_system, is_active)
VALUES
    ('registrar', 'Registrar', 'Creates patients and manages appointments.', true, true),
    ('doctor', 'Doctor', 'Works with schedules, appointments, and medical records.', true, true),
    ('administrator', 'Administrator', 'Manages users, roles, dictionaries, schedules, templates, and audit.', true, true)
ON CONFLICT (code) DO UPDATE
SET
    name = EXCLUDED.name,
    description = EXCLUDED.description,
    is_system = EXCLUDED.is_system,
    is_active = EXCLUDED.is_active,
    updated_at = now();

INSERT INTO mis.permissions (code, name, description)
VALUES
    ('patients.read', 'Read patients', 'View patient cards and search patients.'),
    ('patients.write', 'Write patients', 'Create and update patient cards.'),
    ('appointments.read', 'Read appointments', 'View appointments and appointment statuses.'),
    ('appointments.write', 'Write appointments', 'Create, move, cancel, and update appointments.'),
    ('schedule.read', 'Read schedule', 'View doctor schedules and slots.'),
    ('schedule.write', 'Write schedule', 'Manage doctor schedules, slots, and blocks.'),
    ('medical_records.read', 'Read medical records', 'View medical record history within access rules.'),
    ('medical_records.write', 'Write medical records', 'Create drafts, complete visits, and correct records.'),
    ('templates.use', 'Use templates', 'Use active medical record templates.'),
    ('templates.write', 'Write templates', 'Create and update medical record templates.'),
    ('users.write', 'Write users', 'Create, update, lock, and unlock users.'),
    ('roles.write', 'Write roles', 'Assign roles and maintain role permissions.'),
    ('dictionaries.write', 'Write dictionaries', 'Maintain medical dictionaries.'),
    ('audit.read', 'Read audit', 'View audit logs.'),
    ('reports.read', 'Read reports', 'View operational reports.'),
    ('documents.print', 'Print documents', 'Generate printable visit and appointment documents.')
ON CONFLICT (code) DO UPDATE
SET
    name = EXCLUDED.name,
    description = EXCLUDED.description;

INSERT INTO mis.role_permissions (role_id, permission_id)
SELECT r.role_id, p.permission_id
FROM mis.roles r
JOIN mis.permissions p ON p.code IN (
    'patients.read',
    'patients.write',
    'appointments.read',
    'appointments.write',
    'schedule.read',
    'documents.print'
)
WHERE r.code = 'registrar'
ON CONFLICT DO NOTHING;

INSERT INTO mis.role_permissions (role_id, permission_id)
SELECT r.role_id, p.permission_id
FROM mis.roles r
JOIN mis.permissions p ON p.code IN (
    'patients.read',
    'appointments.read',
    'schedule.read',
    'medical_records.read',
    'medical_records.write',
    'templates.use',
    'documents.print'
)
WHERE r.code = 'doctor'
ON CONFLICT DO NOTHING;

INSERT INTO mis.role_permissions (role_id, permission_id)
SELECT r.role_id, p.permission_id
FROM mis.roles r
JOIN mis.permissions p ON true
WHERE r.code = 'administrator'
ON CONFLICT DO NOTHING;

INSERT INTO mis.appointment_statuses (code, name, sort_order, is_terminal, is_active)
VALUES
    ('scheduled', 'Scheduled', 10, false, true),
    ('arrived', 'Arrived', 20, false, true),
    ('in_progress', 'In progress', 30, false, true),
    ('completed', 'Completed', 40, true, true),
    ('canceled', 'Canceled', 50, true, true),
    ('no_show', 'No show', 60, true, true)
ON CONFLICT (code) DO UPDATE
SET
    name = EXCLUDED.name,
    sort_order = EXCLUDED.sort_order,
    is_terminal = EXCLUDED.is_terminal,
    is_active = EXCLUDED.is_active,
    updated_at = now();

INSERT INTO mis.schedule_slot_statuses (code, name, sort_order, is_bookable, is_active)
VALUES
    ('free', 'Free', 10, true, true),
    ('booked', 'Booked', 20, false, true),
    ('blocked', 'Blocked', 30, false, true)
ON CONFLICT (code) DO UPDATE
SET
    name = EXCLUDED.name,
    sort_order = EXCLUDED.sort_order,
    is_bookable = EXCLUDED.is_bookable,
    is_active = EXCLUDED.is_active,
    updated_at = now();

INSERT INTO mis.medical_record_statuses (code, name, sort_order, is_final, is_active)
VALUES
    ('draft', 'Draft', 10, false, true),
    ('completed', 'Completed', 20, true, true),
    ('corrected', 'Corrected', 30, true, true),
    ('annulled', 'Annulled', 40, true, true)
ON CONFLICT (code) DO UPDATE
SET
    name = EXCLUDED.name,
    sort_order = EXCLUDED.sort_order,
    is_final = EXCLUDED.is_final,
    is_active = EXCLUDED.is_active,
    updated_at = now();

INSERT INTO mis.appointment_sources (code, name, sort_order, is_active)
VALUES
    ('registrar', 'Registrar', 10, true),
    ('phone', 'Phone', 20, true),
    ('walk_in', 'Walk-in', 30, true),
    ('online', 'Online', 40, true),
    ('import', 'Import', 50, true)
ON CONFLICT (code) DO UPDATE
SET
    name = EXCLUDED.name,
    sort_order = EXCLUDED.sort_order,
    is_active = EXCLUDED.is_active,
    updated_at = now();

INSERT INTO mis.document_types (code, name, is_active)
VALUES
    ('passport', 'Passport', true),
    ('insurance_policy', 'Insurance policy', true),
    ('birth_certificate', 'Birth certificate', true)
ON CONFLICT (code) DO UPDATE
SET
    name = EXCLUDED.name,
    is_active = EXCLUDED.is_active,
    updated_at = now();

INSERT INTO mis.cancellation_reasons (code, name, is_active)
VALUES
    ('patient_request', 'Patient request', true),
    ('doctor_unavailable', 'Doctor unavailable', true),
    ('schedule_change', 'Schedule change', true),
    ('duplicate_booking', 'Duplicate booking', true),
    ('other', 'Other', true)
ON CONFLICT (code) DO UPDATE
SET
    name = EXCLUDED.name,
    is_active = EXCLUDED.is_active,
    updated_at = now();

INSERT INTO mis.app_users (
    login,
    password_hash,
    password_hash_algorithm,
    last_name,
    first_name,
    middle_name,
    email,
    is_active,
    is_locked,
    password_must_change
)
VALUES (
    'admin',
    'REPLACE_WITH_ARGON2ID_HASH_BEFORE_ENABLE',
    'argon2id',
    'System',
    'Administrator',
    NULL,
    NULL,
    false,
    true,
    true
)
ON CONFLICT (login) DO NOTHING;

INSERT INTO mis.user_roles (user_id, role_id, assigned_by_user_id)
SELECT u.user_id, r.role_id, NULL
FROM mis.app_users u
JOIN mis.roles r ON r.code = 'administrator'
WHERE u.login = 'admin'
ON CONFLICT DO NOTHING;

COMMIT;
