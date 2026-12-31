CREATE OR REPLACE FUNCTION is_unit_managed_by_user(
    p_unit_id INTEGER,
    p_manager_id INTEGER
)
RETURNS BOOLEAN
LANGUAGE sql
AS $$
    WITH RECURSIVE ancestors AS (
        SELECT u.*, ARRAY[u."Id"] AS visited
        FROM "OrganizationUnits" u
        WHERE u."Id" = p_unit_id

        UNION ALL

        SELECT u.*, a.visited || u."Id"
        FROM "OrganizationUnits" u
        JOIN ancestors a ON u."Id" = a."ParentId"
        WHERE NOT (u."Id" = ANY(a.visited))
    )
    SELECT EXISTS (
        SELECT 1
        FROM ancestors
        WHERE "ManagerUserId" = p_manager_id
    );
$$;
