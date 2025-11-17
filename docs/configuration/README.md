# Configuration & Environment Setup

**Category:** Environment Configuration
**Purpose:** Development environment setup, secrets management, and platform-specific notes

---

## Overview

This folder contains configuration guides, environment setup instructions, and platform-specific notes for SoloManager development.

## Documents in This Folder

### Environment Configuration

- **configuration.md** - General configuration guidelines and environment setup
- **secret-removals.md** - Guide for removing hardcoded secrets and using environment variables
- **windows-notes.md** - Windows-specific setup notes and troubleshooting

---

## Configuration Best Practices

### Environment Variables

- Never commit secrets to version control
- Use `.env.example` with placeholder values
- Store actual secrets in `.env` (gitignored)
- Use Azure Key Vault or similar for production

### Platform-Specific Setup

- **Windows:** See `windows-notes.md` for OS-specific configuration
- **Linux/Mac:** TBD - document as needed

### Development Environment

Standard development setup includes:
- .NET Core 3.1 SDK
- SQL Server access (development database)
- Environment variables configured
- Git hooks installed

---

## Quick Links

- **Parent:** [Documentation Index](../README.md)
- **Related:** [MCP](../mcp/) | [Testing](../testing/)
- **See Also:** [Root CLAUDE.md](../../CLAUDE.md) for development guidelines

---

**Last Updated:** 2025-11-16
**Maintainer:** DevOps Team
