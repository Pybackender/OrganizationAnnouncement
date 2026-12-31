CREATE OR REPLACE FUNCTION get_all_announcements(
    p_title TEXT,
    p_is_published BOOLEAN,
    p_organization_unit_id INTEGER,
    p_from_date TIMESTAMPTZ,
    p_to_date TIMESTAMPTZ,
    p_is_read BOOLEAN,
    p_user_id INTEGER,
    p_role TEXT
)
RETURNS SETOF "Announcements"
LANGUAGE sql
AS $$
    WITH RECURSIVE accessible_units AS (
        SELECT ou."Id"
        FROM "OrganizationUnits" AS ou
        WHERE ou."ManagerUserId" = p_user_id
          AND p_role = 'Manager'

        UNION

        SELECT child."Id"
        FROM "OrganizationUnits" AS child
        INNER JOIN accessible_units AS parent
            ON child."ParentId" = parent."Id"
    )

    SELECT a.*
    FROM "Announcements" AS a
    WHERE
        (
            p_role = 'Admin'

            OR (
                p_role = 'Manager'
                AND a."OrganizationUnitId" IN (
                    SELECT "Id" FROM accessible_units
                )
            )

            OR (
                p_role = 'User'
                AND a."IsPublished" = TRUE
            )
        )

        AND (p_title IS NULL
             OR strpos(a."Title", p_title) > 0)

        AND (p_is_published IS NULL
             OR a."IsPublished" = p_is_published)

        AND (p_organization_unit_id IS NULL
             OR a."OrganizationUnitId" = p_organization_unit_id)

        AND (p_from_date IS NULL
             OR a."CreatedAt" >= p_from_date)

        AND (p_to_date IS NULL
             OR a."CreatedAt" < p_to_date)

        AND (
            p_is_read IS NULL
            OR p_is_read = EXISTS (
                SELECT 1
                FROM "AnnouncementReads" AS ar
                WHERE ar."AnnouncementId" = a."Id"
                  AND ar."UserId" = p_user_id
            )
        );
$$;
