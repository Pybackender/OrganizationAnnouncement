CREATE OR ALTER FUNCTION dbo.get_organization_unit_by_id
(
    @p_id INT
)
RETURNS TABLE
AS
RETURN
(
    SELECT *
    FROM dbo.OrganizationUnits
    WHERE Id = @p_id
);
