CREATE OR ALTER FUNCTION dbo.get_user_by_id
(
    @p_id INT
)
RETURNS TABLE
AS
RETURN
(
    SELECT *
    FROM dbo.Users
    WHERE Id = @p_id
);
