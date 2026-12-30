CREATE OR REPLACE FUNCTION get_announcement_count_by_unit(unit_id INTEGER)
RETURNS INTEGER
LANGUAGE sql
AS $$
    SELECT COUNT(*)::INTEGER
    FROM "Announcements"
    WHERE "OrganizationUnitId" = unit_id;
$$;
