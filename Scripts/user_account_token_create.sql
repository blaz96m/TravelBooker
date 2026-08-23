-- Create user_account_token_table

CREATE TABLE user_account_token 
(
id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
"token" text, 
user_account_login_id bigint NOT NULL,
token_type int NOT NULL,
date_created timestamptz NOT NULL,
date_updated timestamptz NOT NULL,
expiry_date timestamptz NOT NULL,
CONSTRAINT fk_user_account 
	FOREIGN KEY(user_account_login_id)
	REFERENCES user_account_login(id),
CONSTRAINT uq_account_login_id_and_token_type 
UNIQUE (user_account_login_id, token_type)
)


