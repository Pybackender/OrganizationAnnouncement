CREATE OR REPLACE FUNCTION count_announcements_by_status(
    unit_id INTEGER,
    published BOOLEAN
)
RETURNS INTEGER
LANGUAGE sql
AS $$
    SELECT COUNT(*)::INTEGER
    FROM "Announcements"
    WHERE "OrganizationUnitId" = unit_id
      AND "IsPublished" = published;
$$;
