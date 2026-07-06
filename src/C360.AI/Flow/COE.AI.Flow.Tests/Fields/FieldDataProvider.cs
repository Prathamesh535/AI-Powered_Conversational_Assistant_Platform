using COE.AI.Flow.Models;
using COE.AI.Flow.Models.Fields;
using COE.AI.Common.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace COE.AI.Flow.Tests.Fields
{
    public class FieldDataProvider
    {
        public static string GetTestUserJsonText()
        {
            return @"
            {
              'firstName': 'Manuela',
              'lastName': 'Black',
              'dob': '1972-05-22',
              'title': 'Ms.',
              'email': 'staci.bridgemohan10@myguardiangroup.com',
              'mobile': '+18683895839',
              'id': '60f1748098d6ee279b40856f',
              'customer': {
                'customerVerified': true,
                'id': '4defcbebab8ae2a7d89e8957',
                'masterId': '1274450'
              },
              'customerDetails': {
                'customer': {
                  'linkedAuth': false,
                  'testStringArray': [
                        'ABCD',
                        'EFGH'
                  ],
                  'phones': {
                    'mob': '8682811459'
                  },
                  '_id': '60f06f8898d6ee279b3f3ff0',
                  'addresses': {
                    'res': {
                      'city': 'PORT-OF-SPAIN',
                      'country': 'TT',
                      'type': 'RES',
                      'addressLine1': '#21 BRASSO TAMANA ROAD',
                      'addressLine2': 'TABAQUITE'
                    }
                  },
                  'clientStatus': 'A',
                  'dob': '1998-10-10',
                  'firstName': 'JIORDANNE',
                  'gender': 'F',
                  'lastName': 'BEEPOT',
                  'sourceIds': {
                    'ingenium': '0000664244',
                    'TTIngenium': '0000664244',
                    'm': 'Master-1274450',
                    'MDM': 'Master-1274450'
                  },
                  'state': 'BB',
                  'signUpEmail': 'staci.bridgemohan10@myguardiangroup.com',
                  'updatedAt': '2021-04-22T04:00:00.000Z',
                  'masterId': '1274450',
                  'c360Id': '4defcbebab8ae2a7d89e8957',
                  'hasChanges': false,
                  'createdAt': '2021-04-17T04:00:00.000Z',
                  'employers': [
                    {
                      'title': 'teacher',
                      'company': 'MINISTRY OF LABOUR'
                    }
                  ],
                  'ids': {
                    'id': '19981010025'
                  },
                  'exceptionFlag': false,
                  'primaryEmail': 'JIORDANNEBEEPOT@GMAIL.COM',
                  'clientId': '1274450',
                  'fullName': 'JIORDANNE BEEPOT',
                  'title': null,
                  'dateOfBirth': '1998-10-10',
                  'originalSourceIds': [
                    {
                      'id': '0000664244',
                      'source': 'TTIngenium',
                      'matchStatus': 'Unique'
                    },
                    {
                      'id': 'Master-1274450',
                      'source': 'MDM',
                      'matchStatus': 'Master'
                    }
                  ],
                  'sourceArrayIds': [
                    {
                      'system': 'ING',
                      'id': '0000664244'
                    }
                  ],
                  'fullCountry': 'Trinidad and Tobago',
                  'fullRegion': null,
                  'residentialAddress': '#21 BRASSO TAMANA ROAD, TABAQUITE',
                  'fullResidentialAddress': '#21 BRASSO TAMANA ROAD, TABAQUITE, PORT-OF-SPAIN, Trinidad and Tobago',
                  'age': 23
                }
              },
              'agentType': null,
              'expiresIn': 43200,
              'clientExpiresIn': 60,
              'accessToken': 'eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiI2MGYxNzQ4MDk4ZDZlZTI3OWI0MDg1NmYiLCJpYXQiOjE2NTI3MjU0ODksImV4cCI6MTY1Mjc2ODY4OX0.3zUIRsI8euw88cS0gVhfOhWCXS_d_Lg_iNcqG4D5gKY',
              'refreshToken': 'ed956dcb-f57a-4eac-9556-c70dd83bcf4d',
              'lastLoggedInTime': '2022-05-11T07:26:41.618Z',
              'idVerification': {
                'canVerify': true,
                'retryAttemptsExceeded': false,
                'continueApp': 'true'
              },
              'logInTime': 1652725491257,
              'testFloatProp': 1.25
            }";
        }

        public static List<Field> GetGenericFields()
        {
            return new List<Field>
            {
                new Field
                {
                    Key = "HadThirdPartyInjury",
                    Type = FieldType.Simple,
                    Value = true,
                    ValueType = FieldValueType.Boolean,
                },
                new Field
                {
                    Key = "InsuranceCost",
                    Type= FieldType.Simple,
                    ValueType = FieldValueType.Fraction,
                    Value = 123.45,
                },
                new Field
                {
                    Key = "ThirdPartyInjuries",
                    Type = FieldType.ObjectArray,
                    Subfields = new List<Field>
                    {
                        new Field
                        {
                            Key = "0",
                            Type = FieldType.ObjectArrayIndex,
                            Subfields = new List<Field>
                            {
                                new Field
                                {
                                    Key = "Role",
                                    Value = "Passenger",
                                    ValueType = FieldValueType.String,
                                    Type = FieldType.Simple,
                                },
                                new Field
                                {
                                    Key = "ContactNumbers",
                                    Type = FieldType.ObjectArray,
                                    Subfields = new List<Field>
                                    {
                                        new Field
                                        {
                                            Key = "0",
                                            Type = FieldType.ObjectArrayIndex,
                                            Subfields = new List<Field>
                                            {
                                                new Field
                                                {
                                                    Key = "IsPrimary",
                                                    Type = FieldType.Simple,
                                                    ValueType = FieldValueType.Boolean,
                                                    Value = true,
                                                },
                                                new Field
                                                {
                                                    Key = "ContactNumber",
                                                    Type = FieldType.Simple,
                                                    ValueType = FieldValueType.String,
                                                    Value = "8684949501",
                                                },
                                                new Field
                                                {
                                                    Key = "Type",
                                                    Type = FieldType.Simple,
                                                    ValueType = FieldValueType.String,
                                                    Value = "Mobile",
                                                },
                                                new Field
                                                {
                                                    Key = "CreatedOn",
                                                    Type= FieldType.Simple,
                                                    Value = "2020-12-07",
                                                    ValueType= FieldValueType.DateTime,
                                                }
                                            },
                                        },
                                        new Field
                                        {
                                            Key = "1",
                                            Type = FieldType.ObjectArrayIndex,
                                            Subfields = new List<Field>
                                            {
                                                new Field
                                                {
                                                    Key = "IsPrimary",
                                                    Type = FieldType.Simple,
                                                    ValueType = FieldValueType.Boolean,
                                                    Value = false,
                                                },
                                                new Field
                                                {
                                                    Key = "ContactNumber",
                                                    Type = FieldType.Simple,
                                                    ValueType = FieldValueType.String,
                                                    Value = "123456879",
                                                },
                                                new Field
                                                {
                                                    Key = "Type",
                                                    Type = FieldType.Simple,
                                                    ValueType = FieldValueType.String,
                                                    Value = "Home",
                                                },
                                                new Field
                                                {
                                                    Key = "CreatedOn",
                                                    Type= FieldType.Simple,
                                                    Value = "2022-10-03",
                                                    ValueType= FieldValueType.DateTime,
                                                }
                                            },
                                        },
                                    }
                                },
                                new Field
                                {
                                    Key = "EmailAddress",
                                    Value = "person@gmail.com",
                                    ValueType = FieldValueType.String,
                                    Type = FieldType.Simple,
                                }
                            }
                        }
                    }
                },
                new Field
                {
                    Type = FieldType.SimpleArray,
                    Key = "PhoneNumbers",
                    Subfields = new List<Field>
                    {
                        new Field
                        {
                            Key = "0",
                            Type = FieldType.Simple,
                            Value = "1234",
                            ValueType = FieldValueType.String,
                        },
                        new Field
                        {
                            Key = "1",
                            Type = FieldType.Simple,
                            Value = "4567",
                            ValueType = FieldValueType.String,
                        },
                        new Field
                        {
                            Key = "2",
                            Type = FieldType.Simple,
                            Value = "7890",
                            ValueType = FieldValueType.String,
                        },
                        new Field
                        {
                            Key = "3",
                            Type = FieldType.Simple,
                            Value = "0123",
                            ValueType = FieldValueType.String,
                        },
                        new Field
                        {
                            Key = "4",
                            Type = FieldType.Simple,
                            Value = "3456",
                            ValueType = FieldValueType.String,
                        },
                        new Field
                        {
                            Key = "5",
                            Type = FieldType.Simple,
                            Value = "6789",
                            ValueType = FieldValueType.String,
                        },
                    },
                },
            };
        }

        public static C360UserData GetMockUserData()
        {
            return new C360UserData
            {
                AccessToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiI2MmE4ZGQxNWY1N2Q0MTAwM2E0NTg0MGYiLCJpYXQiOjE2ODE5NzYxNjAsImV4cCI6MTY4MjAxOTM2MH0.ZdbYo83HlFgg-0M_qFLUaHqels3tYgzpRE_FVAkGL7M",
                AuthId = "62a8dd15f57d41003a45840f",
                CustomerId = "d44a3fa29fe5b42d1eec4339",
                UserType = "customer",
                FirstName = "LESTER",
                LastName = "CASSIMY",
                Email = "Lester.Cassimy@myguardiangroup.com",
                LoginEmail = "edincebds@gmail.com",
                Phone = "8686403320",
                DateOfBirth = new DateTime(1956, 10, 02),
                Gender = "M",
            };
        }

        public static object GetTestObject()
        {
            var objectString = @"
            {
                'key': 'payload[$index].insuredItems[$index].general.registrationNumber',
                'validKeys': [
                    'payload[5].insuredItems[0].general.registrationNumber',
                    'payload.insuredItems.general'
                ],
                'invalidReasons': [
                    'Reject payload[0] because insured items is empty',
                    'Only append to the final list if the length of the key so far is the same as the initial keyComponents'
                ],
                'responseType': 'ok',
                'success': true,
                'payload': [
                    {
                        'policyId': 'TT APG 0460211',
                        'insuredItems': [
                            {
                                'general': {
                                    'registrationNumber': 'PBN710'
                                },
                                'discounts': {
                                    'other': [
                                        '10.00% ( Underwriter\\Manager Discretion )',
                                        '10.01%'
                                    ]
                                },
                                'namedDrivers': {
                                    'principalDriver': 'Lester Cassimy'
                                }
                            },
                            {
                                'general': {
                                    'registrationNumber': 'PBN711'
                                },
                                'discounts': {
                                    'other': [
                                        '10.00% ( Underwriter\\Manager Discretion )'
                                    ]
                                }
                            }
                        ]
                    },
                    {
                        'policyId': 'TT APU 0571377',
                        'insuredItems': [
                            {
                                'general': {
                                    'registrationNumber': 'PBN710'
                                },
                                'discounts': {
                                    'other': [
                                        '10.00% ( Underwriter\\Manager Discretion )',
                                        '10.01%'
                                    ]
                                },
                                'namedDrivers': {
                                    'principalDriver': 'Lester Cassimy'
                                }
                            },
                            {
                                'general': {
                                    'registrationNumber': 'PBN711'
                                },
                                'discounts': {
                                    'other': [
                                        '10.00% ( Underwriter\\Manager Discretion )',
                                        '10.00% ( Underwriter\\Manager Discretion )',
                                        '10.00% ( Underwriter\\Manager Discretion )',
                                        '10.00% ( Underwriter\\Manager Discretion )',
                                        '10.00% ( Underwriter\\Manager Discretion )',
                                        '10.00% ( Underwriter\\Manager Discretion )'
                                    ]
                                }
                            },
                            {
                                'general': {
                                    'registrationNumber': 'PBN712'
                                }
                            }
                        ]
                    },
                    {
                        'policyId': 'TT APU 0844883',
                        'insuredItems': []
                    },
                    {
                        'policyId': 'TT FHO 0515124',
                        'insuredItems': []
                    },
                    {
                        'policyId': 'TT FHO 0623339',
                        'insuredItems': []
                    },

                    {
                        'policyId': 'TT APG 0669246',
                        'insuredItems': []
                    },
                    {
                        'policyId': 'TT APG 0812783',
                        'insuredItems': []
                    },
                    {
                        'policyId': 'TT APG 0844884',
                        'insuredItems': []
                    },
                    {
                        'policyId': 'TT APU 0488114',
                        'insuredItems': []
                    }
                ],
                'responseDesc': {
                    'code': 200,
                    'message': 'Success'
                }
            }";

            return JsonConvert.DeserializeObject<object>(objectString);
        }

        public static object GetTestHomeClaimResponse()
        {
            var str = @"{
                      'responseType': 'ok',
                      'success': true,
                      'payload': {
                        'locations': [
                          {
                            'policyLocationId': 1,
                            'address': 'Alal Trace Extension, LA PASTORA, SANTA CRUZ',
                            'coverages': [
                              {
                                'title': 'Building',
                                'code': 'BLD',
                                'covered': true,
                                'isNotCovered': false
                              },
                              {
                                'title': 'General Contents',
                                'code': 'CNT',
                                'covered': true,
                                'isNotCovered': false
                              },
                              {
                                'title': 'Valuables',
                                'code': 'VAL',
                                'covered': false,
                                'isNotCovered': true
                              },
                              {
                                'title': 'Computer',
                                'code': 'CMP',
                                'covered': false,
                                'isNotCovered': true
                              }
                            ],
                            'hasClaim': true
                          }
                        ]
                      },
                      'responseDesc': {
                        'code': 200,
                        'message': 'Success'
                      }
                    }";

            return JsonConvert.DeserializeObject<object>(str);
        }
    }
}
