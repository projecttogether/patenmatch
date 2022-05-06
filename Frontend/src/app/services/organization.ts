import { GeoPosition } from './geo-position';

export interface Organization {
  id: string;
  name: string;
  email: string;
  location: GeoPosition;
  max_distance: number;
  capacity: number;
  provided_purposes: number[];
}
