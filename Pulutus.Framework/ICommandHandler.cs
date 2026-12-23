using System;
using System.Threading.Tasks;

namespace Pulutus.Framework
{
	public interface ICommandHandler<in T> where T: ICommand
	{
		Task Handle(T command);
	}
}
