CREATE TABLE lookup.user_account_role (
	id int8 GENERATED ALWAYS AS IDENTITY( INCREMENT BY 1 MINVALUE 1 MAXVALUE 9223372036854775807 START 1 CACHE 1 NO CYCLE) NOT NULL,
	"name" varchar(50) NOT NULL,
	date_created timestamptz DEFAULT now() NOT NULL,
	date_updated timestamptz DEFAULT now() NOT NULL,
	abrv text NOT NULL,
	CONSTRAINT uq_user_account_role_abrv UNIQUE (abrv),
	CONSTRAINT user_account_role_pkey PRIMARY KEY (id)
);