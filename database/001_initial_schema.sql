BEGIN;

CREATE SCHEMA IF NOT EXISTS mis;

CREATE EXTENSION IF NOT EXISTS pgcrypto;
CREATE EXTENSION IF NOT EXISTS citext;
CREATE EXTENSION IF NOT EXISTS btree_gist;

CREATE OR REPLACE FUNCTION mis.set_updated_at()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    NEW.updated_at = now();
    RETURN NEW;
END;
$$;

CREATE OR REPLACE FUNCTION mis.current_app_user_id()
RETURNS uuid
LANGUAGE plpgsql
AS $$
DECLARE
    value text;
BEGIN
    value := current_setting('app.user_id', true);

    IF value IS NULL OR btrim(value) = '' THEN
        RETURN NULL;
    END IF;

    RETURN value::uuid;
EXCEPTION
    WHEN invalid_text_representation THEN
        RETURN NULL;
END;
$$;

CREATE TABLE IF NOT EXISTS mis.roles (
    role_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    code citext NOT NULL UNIQUE,
    name text NOT NULL,
    description text,
    is_system boolean NOT NULL DEFAULT false,
    is_active boolean NOT NULL DEFAULT true,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_roles_code_not_blank CHECK (length(btrim(code::text)) > 0),
    CONSTRAINT chk_roles_name_not_blank CHECK (length(btrim(name)) > 0)
);

CREATE TABLE IF NOT EXISTS mis.permissions (
    permission_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    code citext NOT NULL UNIQUE,
    name text NOT NULL,
    description text,
    created_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_permissions_code_not_blank CHECK (length(btrim(code::text)) > 0),
    CONSTRAINT chk_permissions_name_not_blank CHECK (length(btrim(name)) > 0)
);

CREATE TABLE IF NOT EXISTS mis.role_permissions (
    role_id uuid NOT NULL REFERENCES mis.roles(role_id) ON DELETE CASCADE,
    permission_id uuid NOT NULL REFERENCES mis.permissions(permission_id) ON DELETE CASCADE,
    created_at timestamptz NOT NULL DEFAULT now(),
    PRIMARY KEY (role_id, permission_id)
);

CREATE TABLE IF NOT EXISTS mis.app_users (
    user_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    login citext NOT NULL UNIQUE,
    password_hash text NOT NULL,
    password_hash_algorithm text NOT NULL DEFAULT 'argon2id',
    last_name text NOT NULL,
    first_name text NOT NULL,
    middle_name text,
    email citext UNIQUE,
    phone text,
    is_active boolean NOT NULL DEFAULT true,
    is_locked boolean NOT NULL DEFAULT false,
    password_must_change boolean NOT NULL DEFAULT true,
    failed_login_count integer NOT NULL DEFAULT 0,
    password_changed_at timestamptz,
    last_login_at timestamptz,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_app_users_login_not_blank CHECK (length(btrim(login::text)) > 0),
    CONSTRAINT chk_app_users_password_hash_not_blank CHECK (length(btrim(password_hash)) > 0),
    CONSTRAINT chk_app_users_last_name_not_blank CHECK (length(btrim(last_name)) > 0),
    CONSTRAINT chk_app_users_first_name_not_blank CHECK (length(btrim(first_name)) > 0),
    CONSTRAINT chk_app_users_failed_login_count CHECK (failed_login_count >= 0)
);

CREATE TABLE IF NOT EXISTS mis.user_roles (
    user_id uuid NOT NULL REFERENCES mis.app_users(user_id) ON DELETE CASCADE,
    role_id uuid NOT NULL REFERENCES mis.roles(role_id) ON DELETE RESTRICT,
    assigned_by_user_id uuid REFERENCES mis.app_users(user_id) ON DELETE SET NULL,
    assigned_at timestamptz NOT NULL DEFAULT now(),
    PRIMARY KEY (user_id, role_id)
);

CREATE TABLE IF NOT EXISTS mis.specialties (
    specialty_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    code citext NOT NULL UNIQUE,
    name text NOT NULL,
    is_active boolean NOT NULL DEFAULT true,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_specialties_code_not_blank CHECK (length(btrim(code::text)) > 0),
    CONSTRAINT chk_specialties_name_not_blank CHECK (length(btrim(name)) > 0)
);

CREATE TABLE IF NOT EXISTS mis.offices (
    office_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    code citext NOT NULL UNIQUE,
    name text NOT NULL,
    location text,
    is_active boolean NOT NULL DEFAULT true,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_offices_code_not_blank CHECK (length(btrim(code::text)) > 0),
    CONSTRAINT chk_offices_name_not_blank CHECK (length(btrim(name)) > 0)
);

CREATE TABLE IF NOT EXISTS mis.document_types (
    document_type_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    code citext NOT NULL UNIQUE,
    name text NOT NULL,
    is_active boolean NOT NULL DEFAULT true,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_document_types_code_not_blank CHECK (length(btrim(code::text)) > 0),
    CONSTRAINT chk_document_types_name_not_blank CHECK (length(btrim(name)) > 0)
);

CREATE TABLE IF NOT EXISTS mis.appointment_statuses (
    code citext PRIMARY KEY,
    name text NOT NULL,
    sort_order integer NOT NULL,
    is_terminal boolean NOT NULL DEFAULT false,
    is_active boolean NOT NULL DEFAULT true,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_appointment_statuses_code_not_blank CHECK (length(btrim(code::text)) > 0),
    CONSTRAINT chk_appointment_statuses_sort_order CHECK (sort_order > 0)
);

CREATE TABLE IF NOT EXISTS mis.schedule_slot_statuses (
    code citext PRIMARY KEY,
    name text NOT NULL,
    sort_order integer NOT NULL,
    is_bookable boolean NOT NULL DEFAULT false,
    is_active boolean NOT NULL DEFAULT true,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_schedule_slot_statuses_code_not_blank CHECK (length(btrim(code::text)) > 0),
    CONSTRAINT chk_schedule_slot_statuses_sort_order CHECK (sort_order > 0)
);

CREATE TABLE IF NOT EXISTS mis.medical_record_statuses (
    code citext PRIMARY KEY,
    name text NOT NULL,
    sort_order integer NOT NULL,
    is_final boolean NOT NULL DEFAULT false,
    is_active boolean NOT NULL DEFAULT true,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_medical_record_statuses_code_not_blank CHECK (length(btrim(code::text)) > 0),
    CONSTRAINT chk_medical_record_statuses_sort_order CHECK (sort_order > 0)
);

CREATE TABLE IF NOT EXISTS mis.appointment_sources (
    code citext PRIMARY KEY,
    name text NOT NULL,
    sort_order integer NOT NULL,
    is_active boolean NOT NULL DEFAULT true,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_appointment_sources_code_not_blank CHECK (length(btrim(code::text)) > 0),
    CONSTRAINT chk_appointment_sources_sort_order CHECK (sort_order > 0)
);

CREATE TABLE IF NOT EXISTS mis.cancellation_reasons (
    cancellation_reason_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    code citext NOT NULL UNIQUE,
    name text NOT NULL,
    is_active boolean NOT NULL DEFAULT true,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_cancellation_reasons_code_not_blank CHECK (length(btrim(code::text)) > 0),
    CONSTRAINT chk_cancellation_reasons_name_not_blank CHECK (length(btrim(name)) > 0)
);

CREATE TABLE IF NOT EXISTS mis.doctors (
    doctor_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    user_id uuid UNIQUE REFERENCES mis.app_users(user_id) ON DELETE SET NULL,
    specialty_id uuid NOT NULL REFERENCES mis.specialties(specialty_id) ON DELETE RESTRICT,
    default_office_id uuid REFERENCES mis.offices(office_id) ON DELETE SET NULL,
    last_name text NOT NULL,
    first_name text NOT NULL,
    middle_name text,
    license_number text UNIQUE,
    phone text,
    email citext,
    is_active boolean NOT NULL DEFAULT true,
    created_by_user_id uuid REFERENCES mis.app_users(user_id) ON DELETE SET NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_doctors_last_name_not_blank CHECK (length(btrim(last_name)) > 0),
    CONSTRAINT chk_doctors_first_name_not_blank CHECK (length(btrim(first_name)) > 0)
);

CREATE SEQUENCE IF NOT EXISTS mis.patient_card_number_seq START WITH 1 INCREMENT BY 1;

CREATE TABLE IF NOT EXISTS mis.patients (
    patient_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    card_number text NOT NULL UNIQUE DEFAULT ('P' || lpad(nextval('mis.patient_card_number_seq'::regclass)::text, 8, '0')),
    last_name text NOT NULL,
    first_name text NOT NULL,
    middle_name text,
    birth_date date NOT NULL,
    sex text NOT NULL DEFAULT 'unknown',
    phone text,
    email citext,
    address text,
    is_active boolean NOT NULL DEFAULT true,
    archived_at timestamptz,
    created_by_user_id uuid REFERENCES mis.app_users(user_id) ON DELETE SET NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_patients_card_number_not_blank CHECK (length(btrim(card_number)) > 0),
    CONSTRAINT chk_patients_last_name_not_blank CHECK (length(btrim(last_name)) > 0),
    CONSTRAINT chk_patients_first_name_not_blank CHECK (length(btrim(first_name)) > 0),
    CONSTRAINT chk_patients_sex CHECK (sex IN ('female', 'male', 'other', 'unknown')),
    CONSTRAINT chk_patients_archive_state CHECK ((is_active AND archived_at IS NULL) OR (NOT is_active))
);

CREATE TABLE IF NOT EXISTS mis.patient_documents (
    patient_document_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    patient_id uuid NOT NULL REFERENCES mis.patients(patient_id) ON DELETE CASCADE,
    document_type_id uuid NOT NULL REFERENCES mis.document_types(document_type_id) ON DELETE RESTRICT,
    document_number text NOT NULL,
    issued_by text,
    issued_at date,
    is_primary boolean NOT NULL DEFAULT true,
    is_active boolean NOT NULL DEFAULT true,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_patient_documents_number_not_blank CHECK (length(btrim(document_number)) > 0)
);

CREATE TABLE IF NOT EXISTS mis.doctor_schedule_rules (
    schedule_rule_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    doctor_id uuid NOT NULL REFERENCES mis.doctors(doctor_id) ON DELETE CASCADE,
    office_id uuid REFERENCES mis.offices(office_id) ON DELETE SET NULL,
    day_of_week smallint NOT NULL,
    starts_at time NOT NULL,
    ends_at time NOT NULL,
    slot_duration_minutes integer NOT NULL,
    valid_from date NOT NULL,
    valid_to date,
    is_active boolean NOT NULL DEFAULT true,
    created_by_user_id uuid REFERENCES mis.app_users(user_id) ON DELETE SET NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_schedule_rules_day_of_week CHECK (day_of_week BETWEEN 1 AND 7),
    CONSTRAINT chk_schedule_rules_time_range CHECK (starts_at < ends_at),
    CONSTRAINT chk_schedule_rules_slot_duration CHECK (slot_duration_minutes > 0),
    CONSTRAINT chk_schedule_rules_valid_range CHECK (valid_to IS NULL OR valid_to >= valid_from)
);

CREATE TABLE IF NOT EXISTS mis.schedule_blocks (
    schedule_block_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    doctor_id uuid NOT NULL REFERENCES mis.doctors(doctor_id) ON DELETE CASCADE,
    office_id uuid REFERENCES mis.offices(office_id) ON DELETE SET NULL,
    starts_at timestamptz NOT NULL,
    ends_at timestamptz NOT NULL,
    reason text NOT NULL,
    created_by_user_id uuid REFERENCES mis.app_users(user_id) ON DELETE SET NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_schedule_blocks_time_range CHECK (starts_at < ends_at),
    CONSTRAINT chk_schedule_blocks_reason_not_blank CHECK (length(btrim(reason)) > 0)
);

CREATE TABLE IF NOT EXISTS mis.schedule_slots (
    schedule_slot_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    schedule_rule_id uuid REFERENCES mis.doctor_schedule_rules(schedule_rule_id) ON DELETE SET NULL,
    doctor_id uuid NOT NULL REFERENCES mis.doctors(doctor_id) ON DELETE CASCADE,
    office_id uuid REFERENCES mis.offices(office_id) ON DELETE SET NULL,
    status_code citext NOT NULL DEFAULT 'free' REFERENCES mis.schedule_slot_statuses(code) ON UPDATE CASCADE ON DELETE RESTRICT,
    starts_at timestamptz NOT NULL,
    ends_at timestamptz NOT NULL,
    block_reason text,
    created_by_user_id uuid REFERENCES mis.app_users(user_id) ON DELETE SET NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_schedule_slots_time_range CHECK (starts_at < ends_at),
    CONSTRAINT chk_schedule_slots_block_reason CHECK (status_code <> 'blocked' OR block_reason IS NOT NULL)
);

CREATE TABLE IF NOT EXISTS mis.appointments (
    appointment_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    patient_id uuid NOT NULL REFERENCES mis.patients(patient_id) ON DELETE RESTRICT,
    doctor_id uuid NOT NULL REFERENCES mis.doctors(doctor_id) ON DELETE RESTRICT,
    specialty_id uuid NOT NULL REFERENCES mis.specialties(specialty_id) ON DELETE RESTRICT,
    office_id uuid REFERENCES mis.offices(office_id) ON DELETE SET NULL,
    schedule_slot_id uuid REFERENCES mis.schedule_slots(schedule_slot_id) ON DELETE SET NULL,
    status_code citext NOT NULL DEFAULT 'scheduled' REFERENCES mis.appointment_statuses(code) ON UPDATE CASCADE ON DELETE RESTRICT,
    source_code citext NOT NULL DEFAULT 'registrar' REFERENCES mis.appointment_sources(code) ON UPDATE CASCADE ON DELETE RESTRICT,
    starts_at timestamptz NOT NULL,
    ends_at timestamptz NOT NULL,
    registrar_comment text,
    cancellation_reason_id uuid REFERENCES mis.cancellation_reasons(cancellation_reason_id) ON DELETE SET NULL,
    cancellation_comment text,
    canceled_at timestamptz,
    created_by_user_id uuid REFERENCES mis.app_users(user_id) ON DELETE SET NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_appointments_time_range CHECK (starts_at < ends_at),
    CONSTRAINT chk_appointments_cancel_reason CHECK (
        status_code <> 'canceled'
        OR cancellation_reason_id IS NOT NULL
        OR cancellation_comment IS NOT NULL
    )
);

CREATE TABLE IF NOT EXISTS mis.medical_record_templates (
    template_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    code citext NOT NULL UNIQUE,
    name text NOT NULL,
    specialty_id uuid REFERENCES mis.specialties(specialty_id) ON DELETE SET NULL,
    version integer NOT NULL DEFAULT 1,
    body jsonb NOT NULL DEFAULT '{}'::jsonb,
    is_active boolean NOT NULL DEFAULT true,
    created_by_user_id uuid REFERENCES mis.app_users(user_id) ON DELETE SET NULL,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_medical_record_templates_code_not_blank CHECK (length(btrim(code::text)) > 0),
    CONSTRAINT chk_medical_record_templates_name_not_blank CHECK (length(btrim(name)) > 0),
    CONSTRAINT chk_medical_record_templates_version CHECK (version > 0),
    CONSTRAINT chk_medical_record_templates_body_is_object CHECK (jsonb_typeof(body) = 'object')
);

CREATE TABLE IF NOT EXISTS mis.medical_records (
    medical_record_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    patient_id uuid NOT NULL REFERENCES mis.patients(patient_id) ON DELETE RESTRICT,
    doctor_id uuid NOT NULL REFERENCES mis.doctors(doctor_id) ON DELETE RESTRICT,
    appointment_id uuid NOT NULL UNIQUE REFERENCES mis.appointments(appointment_id) ON DELETE RESTRICT,
    template_id uuid REFERENCES mis.medical_record_templates(template_id) ON DELETE SET NULL,
    status_code citext NOT NULL DEFAULT 'draft' REFERENCES mis.medical_record_statuses(code) ON UPDATE CASCADE ON DELETE RESTRICT,
    complaints text,
    anamnesis text,
    objective_status text,
    diagnosis text,
    prescriptions text,
    recommendations text,
    conclusion text,
    created_by_user_id uuid NOT NULL REFERENCES mis.app_users(user_id) ON DELETE RESTRICT,
    updated_by_user_id uuid REFERENCES mis.app_users(user_id) ON DELETE SET NULL,
    completed_at timestamptz,
    annulled_at timestamptz,
    annulment_reason text,
    created_at timestamptz NOT NULL DEFAULT now(),
    updated_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_medical_records_completed_state CHECK (
        status_code NOT IN ('completed', 'corrected')
        OR completed_at IS NOT NULL
    ),
    CONSTRAINT chk_medical_records_annulled_state CHECK (
        status_code <> 'annulled'
        OR (annulled_at IS NOT NULL AND annulment_reason IS NOT NULL)
    )
);

CREATE TABLE IF NOT EXISTS mis.medical_record_revisions (
    revision_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    medical_record_id uuid NOT NULL REFERENCES mis.medical_records(medical_record_id) ON DELETE RESTRICT,
    revised_by_user_id uuid REFERENCES mis.app_users(user_id) ON DELETE SET NULL,
    revision_reason text,
    previous_values jsonb NOT NULL,
    new_values jsonb NOT NULL,
    created_at timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS mis.medical_record_attachments (
    attachment_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    medical_record_id uuid NOT NULL REFERENCES mis.medical_records(medical_record_id) ON DELETE CASCADE,
    file_name text NOT NULL,
    content_type text,
    storage_uri text NOT NULL,
    file_size_bytes bigint,
    uploaded_by_user_id uuid REFERENCES mis.app_users(user_id) ON DELETE SET NULL,
    uploaded_at timestamptz NOT NULL DEFAULT now(),
    CONSTRAINT chk_medical_record_attachments_file_name_not_blank CHECK (length(btrim(file_name)) > 0),
    CONSTRAINT chk_medical_record_attachments_storage_uri_not_blank CHECK (length(btrim(storage_uri)) > 0),
    CONSTRAINT chk_medical_record_attachments_file_size CHECK (file_size_bytes IS NULL OR file_size_bytes >= 0)
);

CREATE TABLE IF NOT EXISTS mis.audit_logs (
    audit_log_id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    occurred_at timestamptz NOT NULL DEFAULT now(),
    user_id uuid REFERENCES mis.app_users(user_id) ON DELETE SET NULL,
    action text NOT NULL,
    entity_table text NOT NULL,
    entity_id uuid,
    result text NOT NULL DEFAULT 'success',
    old_values jsonb,
    new_values jsonb,
    ip_address inet,
    user_agent text,
    correlation_id uuid,
    CONSTRAINT chk_audit_logs_action_not_blank CHECK (length(btrim(action)) > 0),
    CONSTRAINT chk_audit_logs_entity_table_not_blank CHECK (length(btrim(entity_table)) > 0),
    CONSTRAINT chk_audit_logs_result CHECK (result IN ('success', 'failure', 'denied'))
);

CREATE OR REPLACE FUNCTION mis.prevent_audit_log_mutation()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    RAISE EXCEPTION 'audit_logs is append-only';
END;
$$;

CREATE OR REPLACE FUNCTION mis.audit_row_change()
RETURNS trigger
LANGUAGE plpgsql
AS $$
DECLARE
    id_column text := TG_ARGV[0];
    row_id uuid;
    old_row jsonb;
    new_row jsonb;
    audit_action text;
BEGIN
    IF TG_OP = 'INSERT' THEN
        new_row := to_jsonb(NEW);
        row_id := NULLIF(new_row ->> id_column, '')::uuid;
        audit_action := 'create';
    ELSIF TG_OP = 'UPDATE' THEN
        old_row := to_jsonb(OLD);
        new_row := to_jsonb(NEW);
        row_id := NULLIF(new_row ->> id_column, '')::uuid;
        audit_action := 'update';
    ELSE
        old_row := to_jsonb(OLD);
        row_id := NULLIF(old_row ->> id_column, '')::uuid;
        audit_action := 'delete';
    END IF;

    IF TG_TABLE_NAME = 'app_users' THEN
        old_row := old_row - 'password_hash';
        new_row := new_row - 'password_hash';
    END IF;

    INSERT INTO mis.audit_logs (
        user_id,
        action,
        entity_table,
        entity_id,
        result,
        old_values,
        new_values
    )
    VALUES (
        mis.current_app_user_id(),
        audit_action,
        TG_TABLE_SCHEMA || '.' || TG_TABLE_NAME,
        row_id,
        'success',
        old_row,
        new_row
    );

    IF TG_OP = 'DELETE' THEN
        RETURN OLD;
    END IF;

    RETURN NEW;
END;
$$;

CREATE OR REPLACE FUNCTION mis.track_completed_medical_record_revision()
RETURNS trigger
LANGUAGE plpgsql
AS $$
DECLARE
    reason text;
BEGIN
    IF OLD.status_code IN ('completed', 'corrected')
       AND (to_jsonb(OLD) - 'updated_at') IS DISTINCT FROM (to_jsonb(NEW) - 'updated_at') THEN
        reason := NULLIF(current_setting('app.revision_reason', true), '');

        IF OLD.status_code = 'completed' AND NEW.status_code = 'completed' THEN
            NEW.status_code := 'corrected';
        END IF;

        INSERT INTO mis.medical_record_revisions (
            medical_record_id,
            revised_by_user_id,
            revision_reason,
            previous_values,
            new_values
        )
        VALUES (
            OLD.medical_record_id,
            COALESCE(NEW.updated_by_user_id, mis.current_app_user_id()),
            reason,
            to_jsonb(OLD),
            to_jsonb(NEW)
        );
    END IF;

    RETURN NEW;
END;
$$;

CREATE OR REPLACE FUNCTION mis.prevent_final_medical_record_delete()
RETURNS trigger
LANGUAGE plpgsql
AS $$
BEGIN
    IF OLD.status_code IN ('completed', 'corrected', 'annulled') THEN
        RAISE EXCEPTION 'final medical records must not be physically deleted';
    END IF;

    RETURN OLD;
END;
$$;

CREATE INDEX IF NOT EXISTS ix_user_roles_role_id ON mis.user_roles(role_id);
CREATE INDEX IF NOT EXISTS ix_doctors_specialty_id ON mis.doctors(specialty_id);
CREATE INDEX IF NOT EXISTS ix_patients_duplicate_lookup ON mis.patients(lower(last_name), lower(first_name), birth_date);
CREATE INDEX IF NOT EXISTS ix_patients_phone ON mis.patients(phone);
CREATE INDEX IF NOT EXISTS ix_patient_documents_patient_id ON mis.patient_documents(patient_id);
CREATE UNIQUE INDEX IF NOT EXISTS ux_patient_documents_active_number
    ON mis.patient_documents(document_type_id, document_number)
    WHERE is_active;
CREATE UNIQUE INDEX IF NOT EXISTS ux_patient_documents_primary
    ON mis.patient_documents(patient_id)
    WHERE is_primary AND is_active;
CREATE INDEX IF NOT EXISTS ix_schedule_rules_doctor_day ON mis.doctor_schedule_rules(doctor_id, day_of_week, valid_from);
CREATE INDEX IF NOT EXISTS ix_schedule_blocks_doctor_time ON mis.schedule_blocks(doctor_id, starts_at, ends_at);
CREATE INDEX IF NOT EXISTS ix_schedule_slots_doctor_time ON mis.schedule_slots(doctor_id, starts_at, ends_at);
CREATE INDEX IF NOT EXISTS ix_appointments_patient_time ON mis.appointments(patient_id, starts_at DESC);
CREATE INDEX IF NOT EXISTS ix_appointments_doctor_time ON mis.appointments(doctor_id, starts_at);
CREATE INDEX IF NOT EXISTS ix_appointments_status_time ON mis.appointments(status_code, starts_at);
CREATE UNIQUE INDEX IF NOT EXISTS ux_appointments_active_slot
    ON mis.appointments(schedule_slot_id)
    WHERE schedule_slot_id IS NOT NULL AND status_code <> 'canceled';
CREATE INDEX IF NOT EXISTS ix_medical_records_patient_created ON mis.medical_records(patient_id, created_at DESC);
CREATE INDEX IF NOT EXISTS ix_medical_records_doctor_created ON mis.medical_records(doctor_id, created_at DESC);
CREATE INDEX IF NOT EXISTS ix_medical_record_revisions_record_id ON mis.medical_record_revisions(medical_record_id);
CREATE INDEX IF NOT EXISTS ix_audit_logs_occurred_at ON mis.audit_logs(occurred_at DESC);
CREATE INDEX IF NOT EXISTS ix_audit_logs_user_time ON mis.audit_logs(user_id, occurred_at DESC);
CREATE INDEX IF NOT EXISTS ix_audit_logs_entity ON mis.audit_logs(entity_table, entity_id);

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'ex_schedule_slots_doctor_no_overlap'
          AND conrelid = 'mis.schedule_slots'::regclass
    ) THEN
        ALTER TABLE mis.schedule_slots
            ADD CONSTRAINT ex_schedule_slots_doctor_no_overlap
            EXCLUDE USING gist (
                doctor_id WITH =,
                tstzrange(starts_at, ends_at, '[)') WITH &&
            );
    END IF;
END;
$$;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1
        FROM pg_constraint
        WHERE conname = 'ex_appointments_doctor_active_no_overlap'
          AND conrelid = 'mis.appointments'::regclass
    ) THEN
        ALTER TABLE mis.appointments
            ADD CONSTRAINT ex_appointments_doctor_active_no_overlap
            EXCLUDE USING gist (
                doctor_id WITH =,
                tstzrange(starts_at, ends_at, '[)') WITH &&
            )
            WHERE (status_code IN ('scheduled', 'arrived', 'in_progress', 'completed', 'no_show'));
    END IF;
END;
$$;

DO $$
DECLARE
    table_name text;
BEGIN
    FOREACH table_name IN ARRAY ARRAY[
        'roles',
        'app_users',
        'specialties',
        'offices',
        'document_types',
        'appointment_statuses',
        'schedule_slot_statuses',
        'medical_record_statuses',
        'appointment_sources',
        'cancellation_reasons',
        'doctors',
        'patients',
        'patient_documents',
        'doctor_schedule_rules',
        'schedule_blocks',
        'schedule_slots',
        'appointments',
        'medical_record_templates',
        'medical_records'
    ]
    LOOP
        IF NOT EXISTS (
            SELECT 1
            FROM pg_trigger
            WHERE tgname = 'trg_' || table_name || '_set_updated_at'
              AND tgrelid = format('mis.%I', table_name)::regclass
        ) THEN
            EXECUTE format(
                'CREATE TRIGGER %I BEFORE UPDATE ON mis.%I FOR EACH ROW EXECUTE FUNCTION mis.set_updated_at()',
                'trg_' || table_name || '_set_updated_at',
                table_name
            );
        END IF;
    END LOOP;
END;
$$;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_trigger
        WHERE tgname = 'trg_audit_logs_prevent_mutation'
          AND tgrelid = 'mis.audit_logs'::regclass
    ) THEN
        CREATE TRIGGER trg_audit_logs_prevent_mutation
        BEFORE UPDATE OR DELETE ON mis.audit_logs
        FOR EACH ROW EXECUTE FUNCTION mis.prevent_audit_log_mutation();
    END IF;
END;
$$;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_trigger
        WHERE tgname = 'trg_medical_records_track_completed_revision'
          AND tgrelid = 'mis.medical_records'::regclass
    ) THEN
        CREATE TRIGGER trg_medical_records_track_completed_revision
        BEFORE UPDATE ON mis.medical_records
        FOR EACH ROW EXECUTE FUNCTION mis.track_completed_medical_record_revision();
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_trigger
        WHERE tgname = 'trg_medical_records_prevent_final_delete'
          AND tgrelid = 'mis.medical_records'::regclass
    ) THEN
        CREATE TRIGGER trg_medical_records_prevent_final_delete
        BEFORE DELETE ON mis.medical_records
        FOR EACH ROW EXECUTE FUNCTION mis.prevent_final_medical_record_delete();
    END IF;
END;
$$;

DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_trigger
        WHERE tgname = 'trg_patients_audit'
          AND tgrelid = 'mis.patients'::regclass
    ) THEN
        CREATE TRIGGER trg_patients_audit
        AFTER INSERT OR UPDATE OR DELETE ON mis.patients
        FOR EACH ROW EXECUTE FUNCTION mis.audit_row_change('patient_id');
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_trigger
        WHERE tgname = 'trg_appointments_audit'
          AND tgrelid = 'mis.appointments'::regclass
    ) THEN
        CREATE TRIGGER trg_appointments_audit
        AFTER INSERT OR UPDATE OR DELETE ON mis.appointments
        FOR EACH ROW EXECUTE FUNCTION mis.audit_row_change('appointment_id');
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_trigger
        WHERE tgname = 'trg_medical_records_audit'
          AND tgrelid = 'mis.medical_records'::regclass
    ) THEN
        CREATE TRIGGER trg_medical_records_audit
        AFTER INSERT OR UPDATE OR DELETE ON mis.medical_records
        FOR EACH ROW EXECUTE FUNCTION mis.audit_row_change('medical_record_id');
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_trigger
        WHERE tgname = 'trg_app_users_audit'
          AND tgrelid = 'mis.app_users'::regclass
    ) THEN
        CREATE TRIGGER trg_app_users_audit
        AFTER INSERT OR UPDATE OR DELETE ON mis.app_users
        FOR EACH ROW EXECUTE FUNCTION mis.audit_row_change('user_id');
    END IF;

    IF NOT EXISTS (
        SELECT 1 FROM pg_trigger
        WHERE tgname = 'trg_user_roles_audit'
          AND tgrelid = 'mis.user_roles'::regclass
    ) THEN
        CREATE TRIGGER trg_user_roles_audit
        AFTER INSERT OR DELETE ON mis.user_roles
        FOR EACH ROW EXECUTE FUNCTION mis.audit_row_change('user_id');
    END IF;
END;
$$;

COMMIT;
