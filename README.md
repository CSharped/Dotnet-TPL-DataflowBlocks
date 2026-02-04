# TPL-DataFlowBlocks

Sample .NET 8 console application demonstrating use of TPL Dataflow blocks and a small data-processing pipeline.

## What is in this solution

- `TPL-DataFlowBlocks` (project file: `TPL-DataFlowBlocks.csproj`) — .NET 8 Console App
- Key source files (located in the project folder):
  - `Program.cs` — application entry point
  - `DataProcessingBlocks.cs` — implementation of dataflow blocks / pipeline logic
  - `SecurityEvent.cs` — model representing security event data used by the pipeline

## About TPL (Task Parallel Library) and Dataflow

The Task Parallel Library (TPL) is the .NET framework for expressing parallelism and concurrency using tasks. TPL simplifies writing multi-threaded code by providing a high-level API for creating, scheduling, and composing asynchronous operations.

The `System.Threading.Tasks.Dataflow` library (commonly referred to as TPL Dataflow) builds on TPL and provides a set of composable, in-memory dataflow blocks for building pipelines and actor-style message-processing systems. Key concepts include:

- Blocks such as `BufferBlock`, `TransformBlock`, and `ActionBlock` that encapsulate units of work.
- Linking blocks together to form pipelines.
- Built-in support for asynchronous processing, bounding (backpressure) and completion propagation.
- Easy composition for parallel and ordered processing scenarios.

## Use case solved in this sample

This project demonstrates a small pipeline that receives security event records, performs transformations and filtering, and then forwards results to a sink. The sample showcases:

- How to define and connect TPL Dataflow blocks to form a processing pipeline.
- How to apply asynchronous transforms and parallelize processing where appropriate.
- How to use bounded capacity and backpressure to avoid overwhelming downstream components.
- How completion and cancellation are propagated through the pipeline.

Typical real-world use cases for this pattern include log/event processing, enrichment pipelines, ETL-style workflows, and any scenario that benefits from asynchronous, composable processing with controlled concurrency.

## Requirements

- .NET 8 SDK

## Build and run

1. Open a terminal and change directory to the project folder that contains `TPL-DataFlowBlocks.csproj`.
2. Build: `dotnet build`
3. Run: `dotnet run`

Or run directly against the project file from the solution root:

```
cd <path-to-project-folder-containing-csproj>
dotnet run
```

## Notes

- The project uses `ImplicitUsings` and `Nullable` enabled.
- This repo is intended as an example/demo of using TPL Dataflow blocks in a console app.

## Contributing

Open issues or PRs with improvements or bug fixes.
