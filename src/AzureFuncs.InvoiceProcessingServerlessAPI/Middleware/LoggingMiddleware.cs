using Microsoft.Azure.Functions.Worker.Middleware;

namespace AzureFuncs.InvoiceProcessingServerlessAPI.Middleware;

// A logging middleware class that implements IFunctionsWorkerMiddleware
public class LoggingMiddleware : IFunctionsWorkerMiddleware
{
    public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
    {
        // Get the logger from the context
        var logger = context.GetLogger(context.FunctionDefinition.Name);

        // Log the function name and invocation ID before execution
        logger.LogInformation("Function {FunctionName} started with invocation ID {InvocationId}",
        context.FunctionDefinition.Name, context.InvocationId);

        // Invoke the next middleware in the pipeline
        await next(context);

        // Log the function result after execution
        logger.LogInformation("Function {FunctionName} completed with FunctionId {FunctionId}",
        context.FunctionDefinition.Name, context.FunctionId);
    }
}
