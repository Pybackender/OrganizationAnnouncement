CREATE OR REPLACE FUNCTION get_organization_units_by_manager(p_manager_id INTEGER)
RETURNS SETOF "OrganizationUnits"
LANGUAGE sql
AS $$
    SELECT *
    FROM "OrganizationUnits"
    WHERE "ManagerUserId" = p_manager_id;
$$;
