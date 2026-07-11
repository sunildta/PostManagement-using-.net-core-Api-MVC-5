-- Speeds up refresh-token lookups (hit on every RefreshToken/Login/Logout call).
CREATE INDEX IF NOT EXISTS "IX_RefreshTokens_Token" ON "RefreshTokens"("Token");

-- Speeds up "get all posts by this author" / ownership checks.
CREATE INDEX IF NOT EXISTS "IX_Posts_AuthorId" ON "Posts"("AuthorId");