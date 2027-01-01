CREATE OR ALTER FUNCTION dbo.count_unread_announcements
(
    @p_user_id INT,
    @p_role NVARCHAR(50)
)
RETURNS INT
AS
BEGIN
    DECLARE @result INT;

    SELECT @result = COUNT(*)
    FROM dbo.get_all_announcements(
        NULL,
        NULL,
        NULL,
        NULL,
        NULL,
        0,
        @p_user_id,
        @p_role
    );

    RETURN @result;
END;
