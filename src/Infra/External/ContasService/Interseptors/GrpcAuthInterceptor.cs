using Grpc.Core;
using Grpc.Core.Interceptors;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace Infra.External.ContasService.Interseptors;

public class GrpcAuthInterceptor(
    IHttpContextAccessor httpContextAccessor,
    IOptions<GrpcSettings> options) : Interceptor
{
    private readonly GrpcSettings _grpcSettings = options.Value;

    public override AsyncUnaryCall<TResponse> AsyncUnaryCall<TRequest, TResponse>(
        TRequest request,
        ClientInterceptorContext<TRequest, TResponse> context,
        AsyncUnaryCallContinuation<TRequest, TResponse> continuation)
    {
        var headers = context.Options.Headers ?? new Metadata();

        if (!string.IsNullOrEmpty(_grpcSettings.ApplicationKey))
        {
            headers.Add("ApplicationKey", _grpcSettings.ApplicationKey);
        }

        var token = httpContextAccessor.HttpContext?.Request.Headers["Authorization"].ToString();
        if (!string.IsNullOrEmpty(token))
        {
            headers.Add("Authorization", token);
        }

        var newOptions = context.Options.WithHeaders(headers);
        var newContext = new ClientInterceptorContext<TRequest, TResponse>(context.Method, context.Host, newOptions);

        return continuation(request, newContext);
    }
}
