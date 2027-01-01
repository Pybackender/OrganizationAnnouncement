CREATE OR ALTER FUNCTION dbo.get_announcement_by_id_with_access
(
    @p_announcement_id INT,
    @p_user_id INT,
    @p_role NVARCHAR(50)
)
RETURNS TABLE
AS
RETURN
(
    SELECT *
    FROM dbo.get_all_announcements(
        NULL,
        NULL,
        NULL,
        NULL,
        NULL,
        NULL,
        @p_user_id,
        @p_role
    )
    WHERE Id = @p_announcement_id
);