CREATE OR ALTER FUNCTION dbo.count_announcements_by_status
(
    @p_unit_id INT,
    @p_published BIT,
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
        @p_published,
        @p_unit_id,
        NULL,
        NULL,
        NULL,
        @p_user_id,
        @p_role
    );

    RETURN @result;
END;