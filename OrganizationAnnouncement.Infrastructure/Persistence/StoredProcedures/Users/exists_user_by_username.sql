CREATE OR ALTER FUNCTION dbo.exists_user_by_username
(
    @p_username NVARCHAR(256)
)
RETURNS BIT
AS
BEGIN
    RETURN (
        CASE WHEN EXISTS (
            SELECT 1
            FROM dbo.Users
            WHERE Username = @p_username
        )
        THEN 1 ELSE 0 END
    );
END;
