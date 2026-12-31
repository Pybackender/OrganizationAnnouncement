CREATE OR REPLACE FUNCTION get_announcement_by_id(
    p_announcement_id INTEGER,
    p_user_id INTEGER,
    p_role TEXT
)
RETURNS SETOF "Announcements"
LANGUAGE sql
AS $$
    SELECT *
    FROM get_all_announcements(
        NULL::TEXT,
        NULL::BOOLEAN,
        NULL::INTEGER,
        NULL::TIMESTAMPTZ,
        NULL::TIMESTAMPTZ,
        NULL::BOOLEAN,
        p_user_id,
        p_role
    )
    WHERE "Id" = p_announcement_id;
$$;
