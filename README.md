```mermaid
erDiagram

USERS ||--|| PROFILES : has
USERS ||--|| CREDENTIALS : owns
USERS ||--o{ SESSIONS : creates
SESSIONS ||--o{ REFRESH_TOKENS : contains

USERS ||--o{ CONTACTS : adds
USERS ||--o{ BLOCKS : blocks

USERS }o--o{ ROLES : assigned
ROLES ||--o{ USER_ROLES : links
USERS ||--o{ USER_ROLES : uses

USERS {
  uuid id PK
  string username
  string email
  string phone
  bool verified
  datetime created_at
}

CREDENTIALS {
  uuid id PK
  uuid user_id FK
  string password_hash
  string algo
  datetime last_changed_at
}

SESSIONS {
  uuid id PK
  uuid user_id FK
  string device
  string ip_address
  string user_agent
  datetime created_at
  datetime expires_at
  datetime revoked_at
}

REFRESH_TOKENS {
  uuid id PK
  uuid session_id FK
  string token_hash
  datetime expires_at
  datetime revoked_at
  datetime rotated_at
}

PROFILES {
  uuid user_id PK
  string nickname
  string bio
  string avatar_url
  datetime last_seen
  string status
}

CONTACTS {
  uuid user_id FK
  uuid contact_id FK
  datetime created_at
  bool muted
}

BLOCKS {
  uuid blocker_id FK
  uuid blocked_id FK
  datetime created_at
}

ROLES {
  int id PK
  string name
  string description
}

USER_ROLES {
  uuid user_id FK
  int role_id FK
}