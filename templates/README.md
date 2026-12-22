# Eluvion.Templates

The template `eluvion-agents` writes an `AGENTS.md` for a project that writes its use cases with [Eluvion](https://github.com/Meerownymous/Eluvion). A coding agent reads that file before it writes a line.

We install the templates once:

```bash
dotnet new install Eluvion.Templates
```

## Our coding agent learns Eluvion

As a developer, I want my coding agent to write use cases the way Eluvion intends.

The page of the template says how to pick and name a step, how a use case refuses, and which namespace holds which type. Before its first use case, the agent asks us once whether to add Eluvion.Rules, and notes the answer in the page.

```bash
# In the root of our project, we add the AGENTS.md.
dotnet new eluvion-agents

# Where our project has an AGENTS.md, we keep ours. We write the
# page into a folder of its own and link it from our file.
dotnet new eluvion-agents --output docs/eluvion
```

[The template's AGENTS.md](https://github.com/Meerownymous/Eluvion/blob/main/templates/eluvion-agents/AGENTS.md) shows the page whole. [ADR 0004](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0004-a-projects-agents-learn-eluvion-from-a-template.md) says why the agent learns Eluvion from a template.
