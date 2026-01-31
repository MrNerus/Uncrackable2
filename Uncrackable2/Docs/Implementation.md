# Implementation Phases

## Phase 1: TOTP
- [ ] Add TOTP secret field to accounts
- [ ] Display live TOTP codes with countdown
- [ ] Copy TOTP to clipboard

## Phase 2: Core Vault
- [ ] Master password screen
- [ ] Key derivation
- [ ] SQLite database setup
- [ ] Encryption/decryption service
- [ ] Add/Edit/Delete sites
- [ ] Add/Edit accounts (without TOTP yet)
- [ ] Add/Edit password versions
- [ ] Mark password as current
- [ ] Search/filter sites

## Phase 3: Password History UI
- [ ] Show password version history per account
- [ ] "Show" button to decrypt old passwords
- [ ] Notes field for password changes

## Phase 4: Export & Utilities
- [ ] CSV export with security warning
- [ ] Password generator (random secure passwords)
- [ ] Copy to clipboard with auto-clear
- [ ] Password strength indicator

## Critical Security Checklist
Before you ship this (even to yourself):
- [ ] Salt is randomly generated on first run (not hardcoded)
- [ ] Master password is never stored (only derived key in memory)
- [ ] Encryption key is cleared from memory on app close (if possible)
- [ ] Clipboard auto-clears after 30-60 seconds
- [ ] Database backup reminder (weekly/monthly prompt)
- [ ] Test database corruption recovery (what if SQLite file corrupts?)
- [ ] Wrong password handling (lock out after 5 failed attempts?)