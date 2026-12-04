import { IconButton, Stack, Box } from "@mui/material";
import AddIcon from '@mui/icons-material/Add';
import Typography from '@mui/material/Typography';

import { type ProgramStrategyEvent, type ProgramStrategy} from '../types';
    
import EditingGrid, { type EditingGridColumns } from '@/components/EditingGrid';
import { useQuery } from "@tanstack/react-query";
import {queriesQueryOptions } from "../api/queryOptions";


interface ProgramEventGridProps {
    events: ProgramStrategyEvent[];
    update: (events: ProgramStrategyEvent[]) => void;
    strategy: ProgramStrategy;
} 

const ProgramEventGrid = ({ events, update, strategy }: ProgramEventGridProps) => {

    const { data: availableQueries, isLoading: queriesLoading } = useQuery(queriesQueryOptions());

    const formatQueries = (item: number) => {
        return availableQueries ? availableQueries[item] : item;
    }

    const addEvent = () => {
        const newEventData = [...events, { id: (events.length + 1) * -1, programStrategyId: strategy.id, name: "" } as ProgramStrategyEvent];
        update(newEventData);
    } 
    const removeEvent = (item: ProgramStrategyEvent) => {
        const newEventData = events.filter(x => x.id != item.id)
        update(newEventData)
    }

    const saveEvent = (item: ProgramStrategyEvent) => {
        update(events.map(x => x.id == item.id ? item : x));
    }
    
     const eventGridColumns = [
        { name: 'name', display: 'Name', initialValue: '', type: 'Text' },
        { name: 'promoDays', display: 'Promo Days', initialValue: 0, type: 'Number' },
        { name: 'eventDate', display: 'Date', initialValue: '1/1/1900', type: 'Date' },
        { name: 'queryId', display: 'Query', initialValue: '0', type: 'Select', options: availableQueries, format: formatQueries }
    ] as EditingGridColumns<ProgramStrategyEvent>[]

    return (
        <Box>
            <Stack direction="row" justifyContent="space-between" sx={{ m: 1, p: 1 }}>
                    <Typography variant="h6" >Show Events</Typography>
                    < IconButton onClick={addEvent} >
                        <AddIcon />
                    </IconButton>
            </Stack>
            {events && <EditingGrid gridItems={events} gridFieldColumns={eventGridColumns} deleteItem={removeEvent} saveItem={saveEvent} isLoading={queriesLoading} />}
        </Box>
    );
};

export default ProgramEventGrid;