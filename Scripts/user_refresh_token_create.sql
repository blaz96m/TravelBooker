CREATE TABLE user_refresh_token
(
id int8 GENERATED ALWAYS AS IDENTITY( INCREMENT BY 1 MINVALUE 1 MAXVALUE 9223372036854775807 START 1 CACHE 1 NO CYCLE) NOT NULL,
user_session_id bigint NOT NULL ,
token_hash varchar(44) NOT NULL,
date_created timestamptz NOT NULL DEFAULT now(),
date_updated timestamptz NOT NULL DEFAULT now(),
expires_at timestamptz NOT NULL,
last_activity_at timestamptz NOT NULL,
CONSTRAINT user_refresh_token_pkey PRIMARY KEY (id),
CONSTRAINT fk_user_session_id FOREIGN KEY (user_session_id) REFERENCES user_session (id) ON DELETE CASCADE,
CONSTRAINT uq_token_hash UNIQUE(token_hash)
)