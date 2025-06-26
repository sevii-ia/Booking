




import {createApi, fetchBaseQuery} from "@reduxjs/toolkit/query/react"
import { baseURL } from "../../api/axios";


export const apiCurrencySlice:any = createApi({
    reducerPath:"Currency",
    baseQuery:fetchBaseQuery({baseUrl:""}),
    tagTypes:['Currency'],
    endpoints:(builder)=>({
        getCurrency:builder.query<any,any>({
          query:(todo)=>({
            url:'http://data.fixer.io/api/latest?access_key=<CREDENTIAL>,JPY,EUR',
            method:"POST",
            body:todo
          }),
          providesTags:result=>['Currency']
        }),
    })
})

export const {useGetCurrencyQuery} = apiCurrencySlice