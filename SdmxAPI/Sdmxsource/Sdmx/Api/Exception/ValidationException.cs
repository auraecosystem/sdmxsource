// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ValidationException.cs" company="EUROSTAT">
//   TODO
// </copyright>
// <summary>
//   The validation exception.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace Org.Sdmxsource.Sdmx.Api.Exception
{
    //////////#region Using directives

    //////////using System;

    //////////using Org.Sdmxsource.Sdmx.Api.Constants;
    //////////using Org.Sdmxsource.Sdmx.Api.Model.Objects.Base;

    //////////#endregion

    ///////////// <summary>
    /////////////     The validation exception.
    ///////////// </summary>
    //////////[Serializable]
    //////////public class ValidationException : BaseUncheckedException
    //////////{
    //////////    #region Constructors and Destructors


    //////////    /// <summary>
    //////////    /// Initializes a new instance of the <see cref="ValidationException"/> class.
    //////////    /// </summary>
    //////////    /// <param name="message">
    //////////    /// The message.
    //////////    /// </param>
    //////////    public ValidationException(string message)
    //////////        : base(message)
    //////////    {
    //////////    }

    //////////    /// <summary>
    //////////    /// Initializes a new instance of the <see cref="ValidationException"/> class.
    //////////    /// </summary>
    //////////    /// <param name="exception">
    //////////    /// The exception.
    //////////    /// </param>
    //////////    /// <param name="message">
    //////////    /// The message.
    //////////    /// </param>
    //////////    public ValidationException(Exception exception, string message)
    //////////        : base(message, exception)
    //////////    {
    //////////    }

    //////////    /// <summary>
    //////////    /// Initializes a new instance of the <see cref="ValidationException"/> class.
    //////////    /// </summary>
    //////////    /// <param name="code">
    //////////    /// The code.
    //////////    /// </param>
    //////////    /// <param name="args">
    //////////    /// The args.
    //////////    /// </param>
    //////////    public ValidationException(ExceptionCode code, params object[] args)
    //////////        : base(code, null, null, args)
    //////////    {
    //////////    }

    //////////    /// <summary>
    //////////    /// Initializes a new instance of the <see cref="ValidationException"/> class.
    //////////    /// </summary>
    //////////    /// <param name="exception">
    //////////    /// The exception.
    //////////    /// </param>
    //////////    public ValidationException(Exception exception)
    //////////        : base(null, exception)
    //////////    {
    //////////    }

    //////////    public ValidationException(ExceptionCode code, string message)
    //////////        : base(code, message, null, null)
    //////////    {
            
    //////////    }

    //////////    /// <summary>
    //////////    /// Initializes a new instance of the <see cref="ValidationException"/> class.
    //////////    /// </summary>
    //////////    /// <param name="e">
    //////////    /// The e.
    //////////    /// </param>
    //////////    /// <param name="code">
    //////////    /// The code.
    //////////    /// </param>
    //////////    /// <param name="args"> The args. </param>
    //////////    public ValidationException(Exception e, ExceptionCode code, params object[] args)
    //////////        : base(code, null, e, args)
    //////////    {
    //////////    }
        
    //////////    #endregion

    //////////    #region Public Properties

    //////////    /// <summary>
    //////////    ///     Gets the error type.
    //////////    /// </summary>
    //////////    public override string ErrorType
    //////////    {
    //////////        get
    //////////        {
    //////////            return "Validation Exception";
    //////////        }
    //////////    }

    //////////    public override SdmxErrorCode SdmxErrorCode
    //////////    {
    //////////        get
    //////////        {
    //////////            return SdmxErrorCode.GetFromEnum(SdmxErrorCodeEnumType.SemanticError);
    //////////        }
    //////////    }

    //////////    private static string GetUniqueIdentifiers(IIdentifiableObject identifiableObject)
    //////////    {
    //////////        try
    //////////        {
    //////////            return identifiableObject.Urn.ToString();
    //////////        }
    //////////        catch (Exception)
    //////////        {
    //////////            if (identifiableObject.StructureType.IsMaintainable)
    //////////                return identifiableObject.StructureType + "=" + identifiableObject.MaintainableParent.AgencyId + ":"
    //////////                       + identifiableObject.Id;
    //////////            return identifiableObject.StructureType + "=" + identifiableObject.MaintainableParent.AgencyId + ":"
    //////////                   + identifiableObject.MaintainableParent.Id + identifiableObject.GetFullIdPath(true);
    //////////        }
    //////////    }

    //////////    #endregion
    //////////}
}