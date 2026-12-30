CREATE OR REPLACE FUNCTION get_all_organization_units()
RETURNS SETOF "OrganizationUnits"
LANGUAGE sql
AS $$
    SELECT *
    FROM "OrganizationUnits";
$$;
