CREATE OR REPLACE FUNCTION get_organization_unit_descendants(p_parent_id INTEGER)
RETURNS SETOF "OrganizationUnits"
LANGUAGE sql
AS $$
    WITH RECURSIVE descendants AS (
        SELECT u.*, ARRAY[p_parent_id, u."Id"] AS visited
        FROM "OrganizationUnits" u
        WHERE u."ParentId" = p_parent_id
          AND u."Id" <> p_parent_id

        UNION ALL

        SELECT u.*, d.visited || u."Id"
        FROM "OrganizationUnits" u
        JOIN descendants d ON u."ParentId" = d."Id"
        WHERE NOT (u."Id" = ANY(d.visited))
    )
    SELECT u.*
    FROM "OrganizationUnits" u
    JOIN descendants d ON u."Id" = d."Id";
$$;
