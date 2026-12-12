CREATE TABLE public.user_account_login (
	id int8 GENERATED ALWAYS AS IDENTITY( INCREMENT BY 1 MINVALUE 1 MAXVALUE 9223372036854775807 START 1 CACHE 1 NO CYCLE) NOT NULL,
	email varchar(320) NOT NULL,
	"password" varchar(256) NOT NULL,
	date_created timestamptz NOT NULL,
	date_updated timestamptz NOT NULL,
	is_verified bool DEFAULT false NOT NULL,
	is_deactivation_notification_sent bool DEFAULT false NOT NULL,
	CONSTRAINT uq_email UNIQUE (email),
	CONSTRAINT user_login_pkey PRIMARY KEY (id)
);