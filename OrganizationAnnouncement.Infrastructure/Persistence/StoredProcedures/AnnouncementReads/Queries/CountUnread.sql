CREATE OR REPLACE FUNCTION count_unread_announcements(
    p_user_id INTEGER,
    p_role TEXT
)
RETURNS INTEGER
LANGUAGE sql
AS $$
    SELECT COUNT(*)::INTEGER
    FROM get_all_announcements(
        NULL::TEXT,
        NULL::BOOLEAN,
        NULL::INTEGER,
        NULL::TIMESTAMPTZ,
        NULL::TIMESTAMPTZ,
        FALSE,
        p_user_id,
        p_role
    );
$$;
