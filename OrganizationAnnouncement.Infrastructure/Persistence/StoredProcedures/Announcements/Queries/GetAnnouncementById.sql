CREATE OR REPLACE FUNCTION get_announcement_by_id(announcement_id INTEGER)
RETURNS SETOF "Announcements"
LANGUAGE sql
AS $$
    SELECT *
    FROM "Announcements"
    WHERE "Id" = announcement_id;
$$;
