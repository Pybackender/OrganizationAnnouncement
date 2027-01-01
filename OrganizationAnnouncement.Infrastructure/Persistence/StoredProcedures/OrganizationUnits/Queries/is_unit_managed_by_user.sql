CREATE OR ALTER FUNCTION dbo.is_unit_managed_by_user
(
    @p_unit_id INT,
    @p_manager_id INT
)
RETURNS BIT
AS
BEGIN
    DECLARE @result BIT;

    WITH ancestors AS
    (
        SELECT
            u.Id,
            u.ParentId,
            u.ManagerUserId,
            CAST('/' + CAST(u.Id AS VARCHAR(11)) + '/'
                 AS VARCHAR(MAX)) AS Visited
        FROM dbo.OrganizationUnits AS u
        WHERE u.Id = @p_unit_id

        UNION ALL

        SELECT
            u.Id,
            u.ParentId,
            u.ManagerUserId,
            CAST(a.Visited + CAST(u.Id AS VARCHAR(11)) + '/'
                 AS VARCHAR(MAX))
        FROM dbo.OrganizationUnits AS u
        INNER JOIN ancestors AS a ON u.Id = a.ParentId
        WHERE CHARINDEX(
            '/' + CAST(u.Id AS VARCHAR(11)) + '/',
            a.Visited
        ) = 0
    )
    SELECT @result =
        CASE WHEN EXISTS (
            SELECT 1
            FROM ancestors
            WHERE ManagerUserId = @p_manager_id
        )
        THEN 1 ELSE 0 END
    ;

    RETURN @result;
END;
