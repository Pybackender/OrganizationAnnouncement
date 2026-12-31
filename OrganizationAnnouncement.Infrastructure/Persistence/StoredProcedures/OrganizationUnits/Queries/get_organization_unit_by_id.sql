CREATE OR REPLACE FUNCTION get_organization_unit_by_id(p_id INTEGER)
RETURNS SETOF "OrganizationUnits"
LANGUAGE sql
AS $$
    SELECT *
    FROM "OrganizationUnits"
    WHERE "Id" = p_id;
$$;
