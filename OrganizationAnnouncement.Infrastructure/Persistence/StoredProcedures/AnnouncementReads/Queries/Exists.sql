CREATE OR REPLACE FUNCTION announcement_read_exists(
    p_user_id INTEGER,
    p_announcement_id INTEGER
)
RETURNS BOOLEAN
LANGUAGE sql
AS $$
    SELECT EXISTS (
        SELECT 1
        FROM "AnnouncementReads" AS ar
        WHERE ar."UserId" = p_user_id
          AND ar."AnnouncementId" = p_announcement_id
    );
$$;
