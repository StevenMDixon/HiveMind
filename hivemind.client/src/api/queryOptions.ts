import { queryOptions } from "@tanstack/react-query";
import { getRandomMediabyType } from "./requests";

export const RandomMediaByTypeOptions = (type?: string, library?: string | null) => {
    return queryOptions({
        queryKey: ['Media', type, library],
        queryFn: () => getRandomMediabyType(type, library),
        staleTime: 0, 
    }); 
}