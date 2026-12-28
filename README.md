# What is this?
This is a library providing core system for a visual scripting language called ProtoFlux. ProtoFlux is the visual scripting system used in Resonite.

Resonite is a free social VR sandbox platform, which allows for socialization and collaborative in-game building. While game content can be fully built in-game (either in desktop or VR modes), not every user prefers this workflow. Unity SDK opens a new way to build content for Resonite, by using the Unity Editor and more traditional workflow or existing tooling. 

You can get Resonite free on Steam: https://store.steampowered.com/app/2519830/Resonite/

## Can I use this in my project?
If you find this useful, yes, please do! If other projects use this runtime and contribute back to it to improve the core operations, this helps Resonite as well.

## What is this not?
- Source for most nodes in Resonite
     - These are in separate repo that's tied to FrooxEngine and not currently open sourced
     - We'd eventually like to open those as well, but this is the first step we need to take
- FrooxEngine runtime
     - FrooxEngine (and thus Resonite) uses FrooxEngineExecutionRuntime, which is not part of this repository
     - It does extend from ExecutionRuntime, which provides base behaviors 
- FrooxEngine binding generator
     - This is also separate project that's not part of this repo
     - It will be opened at another point in time 

### Nuget Package
Coming Soon™

## Why open source this?
There are three major reasons:

1) Serve as a reference for anyone using Resonite, making our systems less of a black box
2) Allow for community contributions to improve Resonite more directly
3) Provide useful library for other projects and games written in C#
4) Simplifies development of FrooxEngine & Resonite
    - We currently compile this together with rest of FrooxEngine when deploying through CI/CD
    - Our attempts to use private NuGet ran into a number of issues, making it difficult to incorporate that way
    - With our pipeline, it's not possible to use a different branch for CI/CD builds
    - With this being open, we can just NuGet-tize this normally and reference different NuGets with different branches

# Contributing

### Add tests before you contribute
Add tests to ProtoFlux.Core.Tests if they do not exist yet for whatever code area you're changing

- This should be **separate PR** before your actual changes
- We need to make sure your changes do not break existing behavior (unless it's a bug that you're fixing)

### Add tests for new code
If you're adding new code, please include tests for this as well. This helps us ensure that it keeps working with future changes and there are no surprises.

### Keep PR's simple and to the point
- **DO NOT** mix multiple changes in a PR - keep them separate and easy to review
- The smaller the PR the better - it's easier for us to review
- This is a good resource on good PR's: https://mtlynch.io/code-review-love/

### Make sure none of existing tests fail
Before you make PR ready, make sure all the tests pass! Any breakage will break content in Resonite.

### Benchmark changes
Especially if you're working on optimizations, write Benchmark.NET tests to profile the code in various scenarios!

It's difficult to reason about performance and sometimes changes that might seem like they would be faster actually end up making the code slower as a result - that's why it's important to test.

We will **NOT accept** any optimization PR's without some data showing that they are faster.

### Test with Resonite & community content
If you're modifying existing behavior, compile a new version of this library and put it in Resonite to test with. Run through community content to make sure there's no regressions & breakages in behavior.

If you're a community member interested in getting particular changes into Resonite - help test too!

#### If content breakage is unavoidable
If there's existing Resonite content that depends on a behavior of a bug:
- Document it - what content breaks & why
- You can help by making a "Legacy" method that preserves old behavior if possible
     - A good example on how we handled this in the past (in another library): https://github.com/Yellow-Dog-Man/Elements.Core/blob/main/Elements.Core/LegacyMathHelper.cs
- We'll take care of upgrade paths that will make old content use the old behavior

## What types of contributions are we looking for?
With this runtime being core to Resonite, we're going to be more selective in what types of contributions we'll accept to the core library. If you want to make changes that we would not accept, you are welcome to fork this instead.

- Optimizations
    - Most impactful improvements for Resonite is reducing overhead of the runtime
    - Examples:
         - Short circuiting relays to remove their performance cost
         - Optimizing builds (avoiding use of reflection)
         - Optimizing execution logic
    - We would potentially also accept large contributions adding support for some form of JIT compilation
      - This would need to be done cleanly
      - Must not break existing behaviors
      - We'd recommend submitting design doc first for general approach, especially if it requires changes on FrooxEngine side
- Fixes
     - Any bugs in the runtime itself
     - Any bugs in the core nodes
     - Any bugs in "correctness" of the execution
     - If those change behavior and possibly break existing code, considerations should be made
          - Ideally an upgrade path for preserving legacy behavior should be added
- Tests
    - More tests are good!
    - For most contributions, we ask you add tests first
    - They avoid content breakage when changes happen
    - Add Benchmark.NET tests as well to ensure we don't get regressions

## What contributions are we unlikely to accept?
Anything that requires changes and additions to FrooxEngine can require planning on our side, so we're unlikely to accept PR's adding those.

- Completely new runtimes
  - Designing and adding new runtimes requires planning and coordination with FrooxEngine side, so we are likely to make those implementations on our side
- New nodes
  - These are more of a gray area, as we could accept *some* if they're general enough
  - Generally any nodes that are very specific to some purpose or just combinations of functionality of other nodes we're likely to reject
  - While tempting, this is not intended to be a way to get all the nodes you might want in Resonite in
  - If you *really* want to add a new node and you feel it's general enough, but still want to be safe - open GH issue describing what you want to add first and wait for us to okay it

### We reserve right to reject any contributions
Resonite and its content is highly dependent on this library. Some changes could introduce potential compatibility issues, break content, performance regressions or introduce maintenance burden we are not willing to take on.

As such, we reserve right to reject any changes for any reason - however you are welcome to create a fork for your own project.

We strongly recommend following the steps above to avoid the risk of rejection. If you're unsure, create an issue describing proposed changes first and wait for us to give you a green light.

### Generative AI contribution policy
Any contributions to this and other `Yellow-Dog-Man` public repositories must follow our code contribution policy. Please read the policy here before contributing: https://policies.resonite.com/CodeContributorAI_Policy
