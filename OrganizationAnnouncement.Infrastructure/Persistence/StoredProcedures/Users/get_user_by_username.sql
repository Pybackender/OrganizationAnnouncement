CREATE OR ALTER FUNCTION dbo.get_user_by_username
(
    @p_username NVARCHAR(256)
)
RETURNS TABLE
AS
RETURN
(
    SELECT *
    FROM dbo.Users
    WHERE Username = @p_username
);
