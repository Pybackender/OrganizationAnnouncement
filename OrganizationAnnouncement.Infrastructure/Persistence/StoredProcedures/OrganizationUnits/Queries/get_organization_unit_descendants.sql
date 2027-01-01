CREATE OR ALTER FUNCTION dbo.get_organization_unit_descendants
(
    @p_parent_id INT
)
RETURNS TABLE
AS
RETURN
(
    WITH descendants AS
    (
        SELECT
            u.Id,
            CAST('/' + CAST(@p_parent_id AS VARCHAR(11))
                 + '/' + CAST(u.Id AS VARCHAR(11)) + '/'
                 AS VARCHAR(MAX)) AS Visited
        FROM dbo.OrganizationUnits AS u
        WHERE u.ParentId = @p_parent_id
          AND u.Id <> @p_parent_id

        UNION ALL

        SELECT
            u.Id,
            CAST(d.Visited + CAST(u.Id AS VARCHAR(11)) + '/'
                 AS VARCHAR(MAX))
        FROM dbo.OrganizationUnits AS u
        INNER JOIN descendants AS d ON u.ParentId = d.Id
        WHERE CHARINDEX(
            '/' + CAST(u.Id AS VARCHAR(11)) + '/',
            d.Visited
        ) = 0
    )
    SELECT u.*
    FROM dbo.OrganizationUnits AS u
    INNER JOIN descendants AS d ON u.Id = d.Id
);
