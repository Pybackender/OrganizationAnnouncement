CREATE OR REPLACE FUNCTION count_unread_announcements(
    p_user_id INTEGER,
    p_announcement_ids INTEGER[]
)
RETURNS INTEGER
LANGUAGE sql
AS $$
    SELECT COUNT(*)::INTEGER
    FROM "Announcements" AS a
    WHERE a."Id" = ANY(p_announcement_ids)
      AND NOT EXISTS (
          SELECT 1
          FROM "AnnouncementReads" AS ar
          WHERE ar."AnnouncementId" = a."Id"
            AND ar."UserId" = p_user_id
      );
$$;
