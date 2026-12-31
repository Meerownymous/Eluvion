# Eluvion.Templates

The template `eluvion-agents` adds an `AGENTS.md` to a project that uses [Eluvion](https://github.com/Meerownymous/Eluvion) for its use cases. A coding agent reads that file before it writes any code.

We install the templates once:

```bash
dotnet new install Eluvion.Templates
```

## Our coding agent learns Eluvion

As a developer, I want my coding agent to write use cases the way Eluvion intends.

The file says how to choose and name a step, how a use case refuses, and which namespace has which type. Before its first use case, the agent asks us once whether to add the rules of Eluvion.Snippers. It writes our answer into the file.

```bash
# We add the AGENTS.md in the root of our project.
dotnet new eluvion-agents

# If our project already has an AGENTS.md, we keep it. We write the
# new one into its own folder and link it from ours.
dotnet new eluvion-agents --output docs/eluvion
```

[The template's AGENTS.md](https://github.com/Meerownymous/Eluvion/blob/main/templates/eluvion-agents/AGENTS.md) shows the whole file. [ADR 0004](https://github.com/Meerownymous/Eluvion/blob/main/docs/adr/0004-a-projects-agents-learn-eluvion-from-a-template.md) says why the agent learns Eluvion from a template.
