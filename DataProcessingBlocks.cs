using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading.Tasks.Dataflow;

namespace ConsoleApp7
{
    internal class DataProcessingBlocks
    {
        public DataProcessingBlocks()
        {
        }

        public BufferBlock<SecurityEvent> CreateReceiverBufferBlock()
        {
            var bufferBlock = new BufferBlock<SecurityEvent>(new DataflowBlockOptions()
            {
                BoundedCapacity = 100, // Limit the buffer to hold at most 100 items. This helps prevent unbounded memory growth if the producer is faster than the consumer.
                EnsureOrdered = true // Maintain the order of messages as they are received. This is important if the order of events matters for processing.
            });
            return bufferBlock;
        }

        // Security event validation block
        public TransformBlock<SecurityEvent, SecurityEventToprocess> CreateValidationBlock()
        {
            var validationBlock = new TransformBlock<SecurityEvent, SecurityEventToprocess>(securityEvent =>
            {
                Console.WriteLine($"Validating Security Event ID: {securityEvent.Id}");
                var securityEventToprocess = new SecurityEventToprocess
                {
                    Id = securityEvent.Id,
                    DeviceId = securityEvent.DeviceId,
                    Timestamp = securityEvent.Timestamp,
                    Url = securityEvent.Url
                };
                // Simple validation: check if URL is not null or empty
                if (string.IsNullOrEmpty(securityEvent.Url) || string.IsNullOrEmpty(securityEvent.DeviceId))
                {
                    securityEventToprocess.IsValidForProcessing = false;
                }
                securityEventToprocess.IsValidForProcessing = true;
                return securityEventToprocess;
            },
            new ExecutionDataflowBlockOptions
            {
                MaxDegreeOfParallelism = Environment.ProcessorCount, // Process multiple events in parallel
                BoundedCapacity = 50, // Limit the number of items in the block to prevent overload
                EnsureOrdered = true, // Maintain order of events
            });
            return validationBlock;
        }

        // Security event enrichment block
        public TransformBlock<SecurityEventToprocess, EnrichedSecurityEvent> CreateEnrichmentBlock()
        {
            var enrichmentBlock = new TransformBlock<SecurityEventToprocess, EnrichedSecurityEvent>(Enrich(),
            new ExecutionDataflowBlockOptions
            {
                MaxDegreeOfParallelism = Environment.ProcessorCount, // Process multiple events in parallel
                BoundedCapacity = 50, // Limit the number of items in the block to prevent overload
                EnsureOrdered = true, // Maintain order of events
            });
            return enrichmentBlock;

            static Func<SecurityEventToprocess, EnrichedSecurityEvent> Enrich()
            {
                return securityEventToprocess =>
                {
                    Console.WriteLine("Enriching security event  " + securityEventToprocess.Id);
                    // Simulate enrichment logic
                    var enrichedEvent = new EnrichedSecurityEvent
                    {
                        Id = securityEventToprocess.Id,
                        DeviceId = securityEventToprocess.DeviceId,
                        Timestamp = securityEventToprocess.Timestamp,
                        Url = securityEventToprocess.Url,
                        IsValidForProcessing = securityEventToprocess.IsValidForProcessing,
                        //pick from 5 different categories randomly
                        Category = Random.Shared.Next(1, 6) switch
                        {
                            1 => "Malware",
                            2 => "Phishing",
                            3 => "DDoS",
                            4 => "Data Breach",
                            5 => "Unauthorized Access",
                            _ => "Unknown"
                        },
                        //pick from 5 differnt locations randomly
                        DeviceLocation = Random.Shared.Next(1, 6) switch
                        {
                            1 => "New York, USA",
                            2 => "London, UK",
                            3 => "Berlin, Germany",
                            4 => "Tokyo, Japan",
                            5 => "Sydney, Australia",
                            _ => "Unknown"
                        }
                    };
                    return enrichedEvent;
                };
            }
        }

        // Security event batch block
        public BatchBlock<EnrichedSecurityEvent> CreateBatchBlock(int batchSize)
        {
            var batchBlock = new BatchBlock<EnrichedSecurityEvent>(batchSize,
            new GroupingDataflowBlockOptions
            {
                BoundedCapacity = 20, // Limit the number of batches in the block to prevent overload
                EnsureOrdered = true, // Maintain order of batches
            });
            return batchBlock;
        }

        // Security event storage block
        public ActionBlock<EnrichedSecurityEvent[]> CreateStorageBlock()
        {
            var storageBlock = new ActionBlock<EnrichedSecurityEvent[]>(async enrichedEventsBatch =>
            {
                // Simulate storage logic (e.g., saving to a database)
                await Task.Delay(100); // Simulate some async storage operation
                Console.WriteLine($"Stored batch of {enrichedEventsBatch.Length} enriched security events.");
            },
            new ExecutionDataflowBlockOptions
            {
                MaxDegreeOfParallelism = 4, // Allow multiple storage operations in parallel
                BoundedCapacity = 10, // Limit the number of batches being stored concurrently
                EnsureOrdered = true, // Maintain order of storage operations
            });
            return storageBlock;
        }
    }
}