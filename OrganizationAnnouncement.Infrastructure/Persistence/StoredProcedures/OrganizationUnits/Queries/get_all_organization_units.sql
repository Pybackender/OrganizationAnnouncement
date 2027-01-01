CREATE OR ALTER FUNCTION dbo.get_all_organization_units()
RETURNS TABLE
AS
RETURN
(
    SELECT *
    FROM dbo.OrganizationUnits
);
