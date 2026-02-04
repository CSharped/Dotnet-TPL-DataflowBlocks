using ConsoleApp7;
using System;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

public class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("Hello world");

        var blocks = new DataProcessingBlocks();

        var receiverBlock = blocks.CreateReceiverBufferBlock();

        var validationBlock = blocks.CreateValidationBlock();

        var enrichmentBlock = blocks.CreateEnrichmentBlock();

        var processedBlock = blocks.CreateBatchBlock(10);

        var saveToDatabaseBlock = blocks.CreateStorageBlock();

        receiverBlock.LinkTo(validationBlock, new DataflowLinkOptions { PropagateCompletion = true, });
        validationBlock.LinkTo(enrichmentBlock, new DataflowLinkOptions { PropagateCompletion = true });
        enrichmentBlock.LinkTo(processedBlock, new DataflowLinkOptions { PropagateCompletion = true });
        processedBlock.LinkTo(saveToDatabaseBlock, new DataflowLinkOptions { PropagateCompletion = true });

        // Simulate sending data to the receiver block
        for (int i = 0; i < 100; i++)
        {
            var securityEvent = new SecurityEvent
            {
                Id = i,
                DeviceId = $"Device-{i % 5}",
                Timestamp = DateTime.UtcNow,
                Url = i % 3 == 0 ? null : $"http://example.com/event/{i}"
            };
            Console.WriteLine("Sending security event " + securityEvent.Id);
            await receiverBlock.SendAsync(securityEvent);
        }

        // Signal completion to the head of the pipeline
        receiverBlock.Complete();

        try
        {
            // Wait for the entire pipeline to finish by awaiting the final block's Completion task
            await saveToDatabaseBlock.Completion;
            Console.WriteLine("All pipeline blocks have completed successfully.");
        }
        catch (Exception ex)
        {
            // If any block faults, Completion will fault. Surface the error.
            Console.WriteLine("Pipeline failed: " + ex);
        }
    }
}