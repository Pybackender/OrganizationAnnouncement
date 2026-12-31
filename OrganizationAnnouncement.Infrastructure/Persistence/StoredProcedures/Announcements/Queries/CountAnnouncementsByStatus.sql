CREATE OR REPLACE FUNCTION count_announcements_by_status(
    p_unit_id INTEGER,
    p_published BOOLEAN,
    p_user_id INTEGER,
    p_role TEXT
)
RETURNS INTEGER
LANGUAGE sql
AS $$
    SELECT COUNT(*)::INTEGER
    FROM get_all_announcements(
        NULL::TEXT,
        p_published,
        p_unit_id,
        NULL::TIMESTAMPTZ,
        NULL::TIMESTAMPTZ,
        NULL::BOOLEAN,
        p_user_id,
        p_role
    );
$$;
