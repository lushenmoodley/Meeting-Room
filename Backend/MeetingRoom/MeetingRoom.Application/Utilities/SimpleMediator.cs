using FluentValidation;
using FluentValidation.Results;
using MeetingRoom.Application.Contracts.Persistance;
using MeetingRoom.Application.Exceptions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace MeetingRoom.Application.Utilities
{
    public class SimpleMediator : IMediator
    {
        private readonly IServiceProvider serviceProvider;

        public SimpleMediator(IServiceProvider serviceProvider)
        {
           this.serviceProvider = serviceProvider;     
        }

        public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request)
        {
            var validatorType = typeof(IValidator<>).MakeGenericType(request.GetType());

            var validator = serviceProvider.GetService(validatorType);

            if(validator is not null)
            {
                var validateMethod = validatorType.GetMethod("ValidateAsync");
                var taskToValidate = (Task)validateMethod!.Invoke(validator, new object[] { request, CancellationToken.None });

                await taskToValidate;

                var result = taskToValidate.GetType().GetProperty("Result");
                var validationResult = (FluentValidation.Results.ValidationResult)
                                 result!.GetValue(taskToValidate)!;

                if (!validationResult.IsValid)
                {
                    throw new CustomValidationExceptions(validationResult);
                }

            }

            var handlerType = typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse));

            var handler = serviceProvider.GetService(handlerType);
       
            if (handler is null)
            {
                throw new MediatorException($"Handler was not found for {request.GetType().Name}");
            }

            var method = handlerType.GetMethod("Handle");

            return await (Task<TResponse>)method.Invoke(handler, new object[] { request });
        }

       
    
    }
}
