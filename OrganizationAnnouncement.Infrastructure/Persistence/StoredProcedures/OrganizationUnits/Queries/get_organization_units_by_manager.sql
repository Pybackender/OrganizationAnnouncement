CREATE OR ALTER FUNCTION dbo.get_organization_units_by_manager
(
    @p_manager_id INT
)
RETURNS TABLE
AS
RETURN
(
    SELECT *
    FROM dbo.OrganizationUnits
    WHERE ManagerUserId = @p_manager_id
);
