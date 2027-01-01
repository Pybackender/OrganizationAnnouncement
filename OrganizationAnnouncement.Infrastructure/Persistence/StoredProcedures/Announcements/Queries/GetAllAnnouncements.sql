CREATE OR ALTER FUNCTION dbo.get_all_announcements
(
    @p_title NVARCHAR(MAX),
    @p_is_published BIT,
    @p_organization_unit_id INT,
    @p_from_date DATETIMEOFFSET,
    @p_to_date DATETIMEOFFSET,
    @p_is_read BIT,
    @p_user_id INT,
    @p_role NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    WITH accessible_units AS
    (
        SELECT
            ou.Id,
            CAST('/' + CAST(ou.Id AS VARCHAR(11)) + '/'
                 AS VARCHAR(MAX)) AS Visited
        FROM dbo.OrganizationUnits AS ou
        WHERE ou.ManagerUserId = @p_user_id
          AND @p_role = N'Manager'

        UNION ALL

        SELECT
            child.Id,
            CAST(parent.Visited + CAST(child.Id AS VARCHAR(11)) + '/'
                 AS VARCHAR(MAX))
        FROM dbo.OrganizationUnits AS child
        INNER JOIN accessible_units AS parent
            ON child.ParentId = parent.Id
        WHERE CHARINDEX(
            '/' + CAST(child.Id AS VARCHAR(11)) + '/',
            parent.Visited
        ) = 0
    )
    SELECT a.*
    FROM dbo.Announcements AS a
    WHERE
    (
        @p_role = N'Admin'
        OR
        (
            @p_role = N'Manager'
            AND a.OrganizationUnitId IN
                (SELECT Id FROM accessible_units)
        )
        OR
        (
            @p_role = N'User'
            AND a.IsPublished = 1
        )
    )
    AND (@p_title IS NULL
         OR CHARINDEX(@p_title, a.Title) > 0)
    AND (@p_is_published IS NULL
         OR a.IsPublished = @p_is_published)
    AND (@p_organization_unit_id IS NULL
         OR a.OrganizationUnitId = @p_organization_unit_id)
    AND (@p_from_date IS NULL
         OR a.CreatedAt >= @p_from_date)
    AND (@p_to_date IS NULL
         OR a.CreatedAt < @p_to_date)
    AND
    (
        @p_is_read IS NULL
        OR
        (
            @p_is_read = 1
            AND EXISTS
            (
                SELECT 1
                FROM dbo.AnnouncementReads AS ar
                WHERE ar.AnnouncementId = a.Id
                  AND ar.UserId = @p_user_id
            )
        )
        OR
        (
            @p_is_read = 0
            AND NOT EXISTS
            (
                SELECT 1
                FROM dbo.AnnouncementReads AS ar
                WHERE ar.AnnouncementId = a.Id
                  AND ar.UserId = @p_user_id
            )
        )
    )
);
