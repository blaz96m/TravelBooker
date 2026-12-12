CREATE TABLE public.user_account_token (
	id int8 GENERATED ALWAYS AS IDENTITY( INCREMENT BY 1 MINVALUE 1 MAXVALUE 9223372036854775807 START 1 CACHE 1 NO CYCLE) NOT NULL,
	"token" text NULL,
	user_account_login_id int8 NOT NULL,
	token_type int4 NOT NULL,
	date_created timestamptz NOT NULL,
	date_updated timestamptz NOT NULL,
	expiry_date timestamptz NULL,
	CONSTRAINT uq_account_login_id_and_token_type UNIQUE (user_account_login_id, token_type),
	CONSTRAINT user_account_token_pkey PRIMARY KEY (id),
	CONSTRAINT fk_user_account FOREIGN KEY (user_account_login_id) REFERENCES public.user_account_login(id)
);
