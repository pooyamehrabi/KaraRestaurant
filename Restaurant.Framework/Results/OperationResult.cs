using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Restaurant.Framework.Results
{
	public class OperationResult<TId> : Exception
	{

        public TId? RecordId { get; private set; }
        public string OperationName { get; private set; }
        public bool Success { get; private set; }
        public DateTime OperationDate { get; private set; }
        public string Message { get; private set; }
		public new TId? Data { get; private set; }
		public OperationResult(string OperationName)
        {
            this.OperationName = OperationName;
            this.OperationDate = DateTime.Now;
            this.Success = false;
        }
        public OperationResult<TId> ToSuccess(string Message)
        {
            this.Success = true;
            this.Message = Message;
            return this;

        }

        public OperationResult<TId> ToSuccess(string Message, TId RecordId)
        {
            this.Success = true;
            this.Message = Message;
            this.RecordId = RecordId;
			this.Data = RecordId;
			return this;

        }
		public OperationResult<TId> ToSuccess(TId data)
		{
			this.Success = true;
			this.Data = data;
			return this;
		}
		public OperationResult<TId> ToFail(string Message)
        {
            this.Success = false;
            this.Message = Message;
            return this;

        }
        public OperationResult<TId> ToFail(string Message, TId RecordId)
        {
            this.Success = false;
            this.Message = Message;
            this.RecordId = RecordId;
			this.Data = RecordId;
			return this;

        }
		public static OperationResult<TId> ToFailInstance(string message)
		{
			return new OperationResult<TId>(typeof(TId).Name)
			{
				Success = false,
				Message = message
			};
		}

	}
}
