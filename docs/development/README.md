# Development Documentation & Guides

Complete developer guides for SoloManager project setup, workflows, and best practices.

**Last Updated:** 2025-11-17

---

## Quick Start by Task

### Getting Started (New Developer)
1. **First time?** → [PLUGIN_SETUP_GUIDE.md](PLUGIN_SETUP_GUIDE.md) (5 min)
2. **Need plugins?** → [PLUGIN_REGISTRY.md](../../.claude/PLUGIN_REGISTRY.md) (2 min)
3. **Which agent to use?** → [AGENT_SELECTION_GUIDE.md](AGENT_SELECTION_GUIDE.md) (2 min)

### Plugin & Agent Issues
- **Plugin not loading?** → [PLUGIN_TROUBLESHOOTING.md](PLUGIN_TROUBLESHOOTING.md)
- **Setup problems?** → [PLUGIN_SETUP_GUIDE.md](PLUGIN_SETUP_GUIDE.md)
- **Missing prerequisites?** → [PLUGIN_PREREQUISITES.md](PLUGIN_PREREQUISITES.md)

### Analysis & Planning
- **DX improvement details** → [PLUGIN_DX_ANALYSIS.md](PLUGIN_DX_ANALYSIS.md) (10 issues, root causes)
- **Implementation roadmap** → [PLUGIN_DX_ACTION_PLAN.md](PLUGIN_DX_ACTION_PLAN.md) (phases, timeline)
- **Visual summary** → [PLUGIN_DX_SUMMARY.md](PLUGIN_DX_SUMMARY.md) (diagrams, quick facts)
- **Ready-to-use templates** → [PLUGIN_DX_TEMPLATES.md](PLUGIN_DX_TEMPLATES.md) (copy-paste content)

---

## Documentation Index

### Setup & Configuration
- **[PLUGIN_SETUP_GUIDE.md](PLUGIN_SETUP_GUIDE.md)** - New developer onboarding (5 min setup)
- **[PLUGIN_PREREQUISITES.md](PLUGIN_PREREQUISITES.md)** - Prerequisites and dependencies (when needed)
- **[PLUGIN_TROUBLESHOOTING.md](PLUGIN_TROUBLESHOOTING.md)** - Fix common issues (troubleshooting)

### Agent & Plugin Reference
- **[PLUGIN_REGISTRY.md](../../.claude/PLUGIN_REGISTRY.md)** - Quick reference for all plugins (1-page cheat sheet)
- **[AGENT_SELECTION_GUIDE.md](AGENT_SELECTION_GUIDE.md)** - Choose the right agent (decision tree)
- **[PLUGIN_DX_ANALYSIS.md](PLUGIN_DX_ANALYSIS.md)** - Complete problem analysis (background)

### DX Improvements (Analysis)
- **[PLUGIN_DX_SUMMARY.md](PLUGIN_DX_SUMMARY.md)** - Visual summary with diagrams (2-page overview)
- **[PLUGIN_DX_ACTION_PLAN.md](PLUGIN_DX_ACTION_PLAN.md)** - Implementation phases and timeline (week-by-week)
- **[PLUGIN_DX_ANALYSIS.md](PLUGIN_DX_ANALYSIS.md)** - Deep technical analysis (10 issues, 3 root causes)
- **[PLUGIN_DX_TEMPLATES.md](PLUGIN_DX_TEMPLATES.md)** - Ready-to-use content templates (copy-paste)

---

## File Organization

```
docs/development/
├── README.md                              # This file
├── PLUGIN_SETUP_GUIDE.md                  # Onboarding (5 min)
├── PLUGIN_PREREQUISITES.md                # Requirements & setup
├── PLUGIN_TROUBLESHOOTING.md              # Error recovery
├── AGENT_SELECTION_GUIDE.md               # Decision support
├── PLUGIN_DX_ANALYSIS.md                  # Deep analysis (10 issues)
├── PLUGIN_DX_ACTION_PLAN.md               # Implementation roadmap
├── PLUGIN_DX_SUMMARY.md                   # Visual summary
└── PLUGIN_DX_TEMPLATES.md                 # Ready-to-use templates

Related:
.claude/PLUGIN_REGISTRY.md                # Agent/plugin quick reference
.claude/commands/                         # Slash command automation
.env.example                              # Configuration template
```

---

## Use Cases & Quick Answers

### "I'm new to the team, how do I set up?"
→ [PLUGIN_SETUP_GUIDE.md](PLUGIN_SETUP_GUIDE.md)
**Time:** 5 minutes
**Result:** Working development environment

### "Which agent should I use for this task?"
→ [AGENT_SELECTION_GUIDE.md](AGENT_SELECTION_GUIDE.md)
**Time:** 2 minutes
**Result:** Right agent selected

### "I got an error, how do I fix it?"
→ [PLUGIN_TROUBLESHOOTING.md](PLUGIN_TROUBLESHOOTING.md)
**Time:** 5 minutes
**Result:** Issue resolved or escalation path

### "What plugins/agents are available?"
→ [PLUGIN_REGISTRY.md](../../.claude/PLUGIN_REGISTRY.md)
**Time:** 2 minutes
**Result:** Complete list with descriptions

### "I want to understand the plugin issues"
→ [PLUGIN_DX_ANALYSIS.md](PLUGIN_DX_ANALYSIS.md)
**Time:** 30 minutes
**Result:** Complete understanding of 10 issues

### "I need to implement DX improvements"
→ [PLUGIN_DX_ACTION_PLAN.md](PLUGIN_DX_ACTION_PLAN.md)
**Time:** 5 minutes (planning) + hours (execution)
**Result:** Implementation roadmap

### "Show me the problem visually"
→ [PLUGIN_DX_SUMMARY.md](PLUGIN_DX_SUMMARY.md)
**Time:** 10 minutes
**Result:** Diagrams, metrics, visual understanding

### "I need to create the setup guide for our team"
→ [PLUGIN_DX_TEMPLATES.md](PLUGIN_DX_TEMPLATES.md)
**Time:** 30 minutes
**Result:** Ready-to-use content

---

## Common Documentation Patterns

### For New Developers
1. Start: [PLUGIN_SETUP_GUIDE.md](PLUGIN_SETUP_GUIDE.md)
2. Reference: [PLUGIN_REGISTRY.md](../../.claude/PLUGIN_REGISTRY.md)
3. Questions: [AGENT_SELECTION_GUIDE.md](AGENT_SELECTION_GUIDE.md)
4. Issues: [PLUGIN_TROUBLESHOOTING.md](PLUGIN_TROUBLESHOOTING.md)

### For Team Leads
1. Overview: [PLUGIN_DX_SUMMARY.md](PLUGIN_DX_SUMMARY.md)
2. Details: [PLUGIN_DX_ANALYSIS.md](PLUGIN_DX_ANALYSIS.md)
3. Planning: [PLUGIN_DX_ACTION_PLAN.md](PLUGIN_DX_ACTION_PLAN.md)
4. Templates: [PLUGIN_DX_TEMPLATES.md](PLUGIN_DX_TEMPLATES.md)

### For DevOps/Configuration
1. Setup: [PLUGIN_SETUP_GUIDE.md](PLUGIN_SETUP_GUIDE.md)
2. Prerequisites: [PLUGIN_PREREQUISITES.md](PLUGIN_PREREQUISITES.md)
3. Validation: See `.claude/scripts/validate-plugins.ps1`
4. Config: See `.env.example`

---

## Related Documentation

### Project-Level
- [Project README.md](../../README.md) - Project overview
- [Project CLAUDE.md](../../CLAUDE.md) - Development guidelines and AI instructions

### Agent Documentation
- [Error Specialist Mapping](../specialists/error-specialist-mapping.md) - Auto-invocation rules
- [Agent Capability Review](../meta/META_REVIEW_SOLOMANAGER_AGENTS.md) - Agent effectiveness analysis

### MCP Documentation
- [MCP Quick Reference](../mcp/MCP-QUICK-REFERENCE.md) - 5-min cheat sheet
- [MCP Workflow Examples](../mcp/MCP-WORKFLOW-EXAMPLES.md) - Real-world examples
- [MCP Capability Matrix](../mcp/mcp-capability-matrix.md) - Complete analysis

### Configuration
- [Configuration Guide](../configuration/configuration.md) - Env vars and setup
- [Windows Development Notes](../configuration/windows-notes.md) - Platform-specific

---

## Document Maintenance

**Maintainer:** Development Team
**Last Updated:** 2025-11-17
**Review Schedule:** Monthly (first Monday)
**Archive Schedule:** Annually (Dec 31) or when outdated

### Update Frequency
- Setup guides: As prerequisites change
- Troubleshooting: As new issues emerge
- Agent documentation: As agents updated
- DX analysis: Quarterly (with metrics)

---

## Getting Help

### Can't find what you need?
1. Check this README (overview + links)
2. Search related docs (use Ctrl+F)
3. Ask in #development Slack channel
4. Create GitHub issue if it's a bug

### Found a problem with documentation?
1. Report via #documentation channel
2. Or: Create a PR with the fix
3. Or: Create a GitHub issue

### Suggestion for improvement?
1. Add to docs/development/FEEDBACK.md (create if needed)
2. Or: Discuss in team meeting
3. Or: Create GitHub issue with label `documentation`

---

## Navigation Tips

**All Links in This Document Are Relative**
- Paths starting with `../` go up one level (to `docs/`)
- Paths starting with `../../` go up two levels (to project root)
- `[PLUGIN_REGISTRY.md](../../.claude/PLUGIN_REGISTRY.md)` → `.claude/PLUGIN_REGISTRY.md`

**Markdown Navigation**
- Use Ctrl+Click to follow links
- Use Ctrl+Shift+O to show document outline
- Use Ctrl+F to search within document

---

## Documentation Standards

All development documentation follows:
- **Clarity:** Beginner-friendly language
- **Brevity:** Concise; link to details
- **Currency:** Updated regularly
- **Organization:** Consistent structure
- **Navigation:** Clear linking between docs

---

## See Also

**Complete Documentation Hub:** [docs/README.md](../README.md)
**Project Guidelines:** [CLAUDE.md](../../CLAUDE.md)
**Active Plans:** [docs/plans/README.md](../plans/README.md)
**Troubleshooting:** [docs/troubleshooting.md](../troubleshooting.md)

---

*Last Updated: 2025-11-17*
*Maintainer: Development Experience Team*
*Next Review: 2025-12-01*
