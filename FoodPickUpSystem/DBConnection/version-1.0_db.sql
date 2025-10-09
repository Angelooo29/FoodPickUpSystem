use fps_db;

ALTER TABLE Users DROP CHECK users_chk_3;
ALTER TABLE Users
DROP COLUMN id_number;


SELECT * FROM fps_db.Users;