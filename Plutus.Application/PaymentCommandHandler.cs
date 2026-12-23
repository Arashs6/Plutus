using System;
using System.Collections.Generic;
using System.Text;
using Plutus.Application.Contract;
using Pulutus.Framework;

namespace Plutus.Application
{
	internal class PaymentCommandHandler : ICommandHandler<CreatePaymentCommand>
	{
		public Task Handle(CreatePaymentCommand command)
		{
			throw new NotImplementedException();
		}
	}
}
