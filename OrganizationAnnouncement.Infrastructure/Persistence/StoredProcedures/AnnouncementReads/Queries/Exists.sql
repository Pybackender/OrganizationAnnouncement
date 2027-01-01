CREATE OR ALTER FUNCTION dbo.announcement_read_exists
(
    @user_id INT,
    @announcement_id INT
)
RETURNS BIT
AS
BEGIN
    RETURN (
        CASE WHEN EXISTS (
            SELECT 1
            FROM dbo.AnnouncementReads AS ar
            WHERE ar.UserId = @user_id
              AND ar.AnnouncementId = @announcement_id
        )
        THEN 1 ELSE 0 END
    );
END;
