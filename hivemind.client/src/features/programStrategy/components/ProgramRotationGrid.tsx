import { IconButton, Stack, Box } from "@mui/material";
import AddIcon from '@mui/icons-material/Add';
import Typography from '@mui/material/Typography';

import { type ProgramStrategy, type ProgramStrategyRotation } from '../types';
    
import EditingGrid, { type EditingGridColumns } from '@/components/EditingGrid';
import { useQuery } from "@tanstack/react-query";
import {recurrenceOptionsQueryOptions, showsListQueryOptions } from "../api/queryOptions";


interface ProgramRotationGridProps {
    rotations: ProgramStrategyRotation[];
    update: (rotations: ProgramStrategyRotation[]) => void;
    strategy: ProgramStrategy;
} 

const ProgramRotationGrid = ({ rotations, update, strategy }: ProgramRotationGridProps) => {

    const { data: availableShows, isLoading: showsLoading } = useQuery(showsListQueryOptions());

    const {data: recurrenceOptions, isLoading: recurrenceLoading } = useQuery(recurrenceOptionsQueryOptions());

    const saveRotation = (item: ProgramStrategyRotation) => {
            update(rotations.map(x => x.id == item.id ? item : x));
    }
    
    const addRotation = () => {
        const newRotationData = [...rotations, { id: (rotations.length + 1) * -1, programStrategyId: strategy.id, name: "", showId: 0, season: 0, recurrence: 0, interval: 0 } as ProgramStrategyRotation];
        update(newRotationData);
    }

    const removeRotation = (item: ProgramStrategyRotation) => {
        const newRotationData = rotations.filter(x => x.id != item.id)
        update(newRotationData)
    }

    const formatShow = (item: number) => {
        return availableShows ? availableShows[item] : item;
    }

    const formatRecurrence = (item: number) => {
        return recurrenceOptions ? recurrenceOptions[item] : item;
    }

    const rotationGridColumns = [
        { name: 'showId', display: 'Show', initialValue: 0, type: 'Select', options: availableShows, format: formatShow },
        { name: 'season', display: 'Season', initialValue: 0, type: 'Number' },
        { name: 'startDate', display: 'Start Date', initialValue: '1/1/1900', type: 'Date' },
        { name: 'recurrence', display: 'Recurrence', initialValue: 0, type: 'Select', options: recurrenceOptions, format: formatRecurrence },
        { name: 'interval', display: 'Interval', initialValue: 0, type: 'Number' }
    ] as EditingGridColumns<ProgramStrategyRotation>[]


    return (
        <Box>
            <Stack direction="row" justifyContent="space-between" sx={{ m: 1, p: 1 }}>
                    <Typography variant="h6" >Show Rotations</Typography>
                    < IconButton onClick={addRotation} >
                        <AddIcon />
                    </IconButton>
            </Stack>
            {rotations && <EditingGrid gridItems={rotations} gridFieldColumns={rotationGridColumns} deleteItem={removeRotation} saveItem={saveRotation} isLoading={showsLoading || recurrenceLoading} />}
        </Box>
    );
};

export default ProgramRotationGrid;