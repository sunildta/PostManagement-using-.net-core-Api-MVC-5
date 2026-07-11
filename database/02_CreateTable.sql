-- Connect to the PostManagementDb database before running this script.

CREATE TABLE IF NOT EXISTS "Users" (
    "Id"            INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "Username"      VARCHAR(50)    NOT NULL,
    "Email"         VARCHAR(100)   NOT NULL,
    "PasswordHash"  VARCHAR(255)   NOT NULL,
    "Role"          VARCHAR(20)    NOT NULL DEFAULT 'User',
    "IsActive"      BOOLEAN        NOT NULL DEFAULT TRUE,
    "CreatedAt"     TIMESTAMPTZ    NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC'),
    CONSTRAINT "UQ_Users_Username" UNIQUE ("Username"),
    CONSTRAINT "UQ_Users_Email" UNIQUE ("Email")
);

CREATE TABLE IF NOT EXISTS "RefreshTokens" (
    "Id"                INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "UserId"            INT            NOT NULL,
    "Token"             VARCHAR(500)   NOT NULL,
    "ExpiresAt"         TIMESTAMPTZ    NOT NULL,
    "CreatedAt"         TIMESTAMPTZ    NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC'),
    "RevokedAt"         TIMESTAMPTZ    NULL,
    "ReplacedByToken"   VARCHAR(500)   NULL,
    CONSTRAINT "FK_RefreshTokens_Users" FOREIGN KEY ("UserId") REFERENCES "Users"("Id") ON DELETE CASCADE
);

CREATE TABLE IF NOT EXISTS "Posts" (
    "Id"          INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    "Title"       VARCHAR(200)   NOT NULL,
    "Content"     TEXT           NOT NULL,
    "AuthorId"    INT            NOT NULL,
    "CreatedAt"   TIMESTAMPTZ    NOT NULL DEFAULT (NOW() AT TIME ZONE 'UTC'),
    "UpdatedAt"   TIMESTAMPTZ    NULL,
    CONSTRAINT "FK_Posts_Users" FOREIGN KEY ("AuthorId") REFERENCES "Users"("Id") ON DELETE CASCADE
);
