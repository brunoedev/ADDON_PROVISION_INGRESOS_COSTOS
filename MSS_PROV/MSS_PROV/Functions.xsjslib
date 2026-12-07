var METHOD_NOT_ALLOWED = $.net.http.METHOD_NOT_ALLOWED;
var INTERNAL_SERVER_ERROR = $.net.http.INTERNAL_SERVER_ERROR;
var CREATED = $.net.http.CREATED;
var STATUS_OK = $.net.http.OK;
var BAD_REQUEST = $.net.http.BAD_REQUEST;
var METHOD_GET = $.net.http.GET;
var METHOD_POST = $.net.http.POST;
var TAB_COSTO_FACT ='"PCH1"';
var TAB_INGRESO_FACT ='"INV1"';
var BASE_TYPE_C ='20';
var BASE_TYPE_I ='17';
//COSTOS
var TAB_FACTURA_CAB_C_ENTRADA = '"OPCH"';
var TAB_FACTURA_CAB_C_DEVOL = '"ORPC"';

var TAB_FACTURA_C_ENTRADA = '"PCH1"';
var BASE_TYPE_C_ENTRADA = '20';
var TAB_NOTACRE_C_DEVOL = '"RPC1"';
var BASE_TYPE_C_DEVOL = '234000032';
//INGRESOS
var TAB_FACTURA_CAB_I_ENTREGA = '"OINV"';
var TAB_FACTURA_CAB_I_DEVOL = '"ORIN"';

var TAB_FACTURA_I_ENTREGA = '"INV1"';
var BASE_TYPE_I_ENTREGA = '17';
var TAB_NOTACRE_I_DEVOL = '"RIN1"';
var BASE_TYPE_I_DEVOL = '234000031';

var TAB_CS_FACT = '"OPDN"';
var TAB_CS_DEV = '"OPRR"';
var TAB_IN_FACT = '"ORDR"';
var TAB_IN_DEV = '"ORRR"';

//tablas cabecera documentos
var TAB_CS_ENT = '"OPDN"';
var TAB_CS_DME = '"OPRR"';
var TAB_IN_ENT = '"ORDR"';
var TAB_IN_DME = '"ORRR"';

//tabla detalle documentos
var TAB_CS_ENT1 = '"PDN1"';
var TAB_CS_DME1 = '"PRR1"';
var TAB_IN_ENT1 = '"RDR1"';
var TAB_IN_DME1 = '"RRR1"';

//serie folio
var C_PREF_FOLIO = "U_MSSL_FPC";
var C_NUM_FOLIO = "U_MSSL_FNC";
var I_PREF_FOLIO = "U_MSS_PRFI";
var I_NUM_FOLIO = "U_MSS_NUFI";

var res = {
    message : "",
    status : STATUS_OK,
    success : true
};

var resError = {
    message : "Internal error",
    status : INTERNAL_SERVER_ERROR,
    success : false
};

function validateInput(requestMethod,requireParams){ 
    
	/*var contentType = $.request.contentType;
	if ( contentType === null || contentType.startsWith("application/json") === false){
	    res.status = INTERNAL_SERVER_ERROR;
	    res.message = "Wrong content type request use application/json";
		res.success = false;
	}else 
	*/
	if(requireParams && $.request.parameters.length === 0){
	    res.status = BAD_REQUEST;
	    res.message = "Worng number of parameters";
	    res.success = false;
	}else if($.request.method !== requestMethod){
	    res.status = METHOD_NOT_ALLOWED;
	    res.message = "Worng request method";
	    res.success = false;
	}
	
	return res;
}

function setResponse(status, message){
    $.response.contentType = "application/json";
    $.response.status = status;
    $.response.setBody(JSON.stringify(message));
}

function CreateJSONObject(Code, Message)
{
	var ObjMessage;
	
	ObjMessage = '{"code": ' + Code + ', ';
	ObjMessage += '"message": {"lang": "en-us", ';
	ObjMessage += '"value": ' + Message + '}}';
	
	return ObjMessage;
}

function CreateJSONMessage(Code, Message)
{
	var ObjMessage;
	
	ObjMessage = '{"code": ' + Code + ', ';
	ObjMessage += '"message": {"lang": "en-us", ';
	ObjMessage += '"value": "' + Message + '"}}';
	
	return ObjMessage;
}

function DisplayJSON(Response, objType)
{
	$.response.contentType = "application/json";
	$.response.setBody(Response);
	
	switch(objType)
	{
		case "MessageSuccess":
	        $.response.status = $.net.http.OK;
	        break;
	    default:
	        $.response.status = $.net.http.OK;
	        break;
	}
}

function CreateResponse(MessageType, ObjResponse, ObjCount)
{
	var jsonResponse;
	
	switch(MessageType)
	{
		case "MessageSuccess":
			jsonResponse = '{"ResponseStatus": "Success", ';
			jsonResponse += '"ResponseType": "Message", ';
			jsonResponse += '"ResponseCount": 1, ';
			jsonResponse += '"Response": ' + ObjResponse + '}';				
			break;
			
		case "ObjectSuccess":
			jsonResponse = '{"ResponseStatus": "Success", ';
			jsonResponse += '"ResponseType": "Object", ';
			jsonResponse += '"ResponseCount": ' + ObjCount + ', ';
			jsonResponse += '"Response": ' + ObjResponse + '}';
			break;
		
		case "MessageError":
			jsonResponse = '{"ResponseStatus": "Error", ';
			jsonResponse += '"ResponseType": "Message", ';
			jsonResponse += '"ResponseCount": 1, ';
			jsonResponse += '"Response": ' + ObjResponse + '}';				
			break;
			
		default:
			jsonResponse = '{"ResponseStatus": "Error", ';
			jsonResponse += '"ResponseType": "Message", ';
			jsonResponse += '"ResponseCount": 1, ';
			jsonResponse += '"Response": ' + ObjResponse + '}';				
			break;
	}
	
	return jsonResponse;
}

function execQuery(query){
    var conn = $.hdb.getConnection();
	var rs = conn.executeQuery(query);
	conn.close();
	
	var mResult = [];
	var i;
	
	for(i = 0; i < rs.length ; i++)
	{
		mResult.push(rs[i]);
	}
	
	return mResult;
}

function updateData(query){
    var conn = $.db.getConnection();
    var objCount = 0;
    
    var pstmt = conn.prepareStatement(query);   
        objCount = pstmt.executeUpdate();
        
        conn.commit();
        conn.close();
    return objCount;
}
